using backend.data;
using backend.Models;
using backend.Models.DTOs;
using MongoDB.Driver;
using MongoDB.Bson;
using backend.Configuration;
using backend.DTOs.Common;
using System.Text.RegularExpressions;

namespace backend.Services;

public class AuthService
{
    private readonly MongoDbContext _dbcontext;
    private readonly PasswordService _passwordService;
    private readonly TokenService _tokenService;
    private readonly JwtSettings _jwtSetting;
    public AuthService(MongoDbContext context, PasswordService passwordService, TokenService tokenService, JwtSettings jwtSettings)
    {
        _dbcontext = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _jwtSetting = jwtSettings;

    }

    public async Task<ApiResponse<object>> Register(RegisterRequest request)
    {
        var response = new ApiResponse<object>();

        var phone = request.phone.Trim();

        if (!Regex.IsMatch(phone, "^[6-9][0-9]{9}$"))
            return response.ErrorResponse("Please enter a valid 10-digit Indian mobile number.");

        var normalizedPhone = "+91" + phone;
        var existingUser = await _dbcontext.Users
            .Find(user => user.Phone == normalizedPhone)
            .FirstOrDefaultAsync();

        if (existingUser is not null)
            return response.ErrorResponse("Phone number is already registered.");

        var user = new User
        {
            Name = request.name.Trim(),
            Phone = normalizedPhone,
            Role = UserRole.Customer,
            IsActive = true
        };

        user.PasswordHash = _passwordService.HashPassword(user, request.password);

        try
        {
            await _dbcontext.Users.InsertOneAsync(user);

            return ApiResponse<object>.SuccessResponse(
                null,
                "User registered successfully."
            );
        }
        catch (MongoWriteException)
        {
            return response.ErrorResponse(
                "Unable to register user. Phone number may already be registered."
            );
        }
    }
    public async Task<ApiResponse<AuthTokenResult>> Login(LoginRequest request)
    {
        var response = new ApiResponse<AuthTokenResult>();
        try
        {

            var normalizedPhone = request.Phone.Trim();

            var user = await _dbcontext.Users
                .Find(user => user.Phone == normalizedPhone)
                .FirstOrDefaultAsync();

            if (user is null || !user.IsActive)
                return response.ErrorResponse("Invalid phone number or password.");

            if (!_passwordService.VerifyPassword(user, request.Password, user.PasswordHash))
                return response.ErrorResponse("Invalid phone number or password.");

            if (_passwordService.NeedsRehash(user, request.Password, user.PasswordHash))
            {
                var newPasswordHash = _passwordService.HashPassword(user, request.Password);

                var passwordUpdate = Builders<User>.Update
                    .Set(user => user.PasswordHash, newPasswordHash);

                await _dbcontext.Users.UpdateOneAsync(
                    existingUser => existingUser.Id == user.Id,
                    passwordUpdate
                );
            }

            var accessToken = _tokenService.GenerateToken(user);
            var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSetting.ExpirationMinutes);

            var refreshToken = _tokenService.CreateRefreshToken();
            var refreshTokenExpireAt = DateTime.UtcNow.AddDays(
                _jwtSetting.RefreshTokenExpirationDays
            );

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokenService.HashToken(refreshToken),
                ExpiresAt = refreshTokenExpireAt
            };

            await _dbcontext.RefreshTokens.InsertOneAsync(refreshTokenEntity);

            var result = new AuthTokenResult
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessTokenExpiresAt,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = refreshTokenExpireAt,
                User = new UserProfileResponse
                {
                    Id = user.Id.ToString(),
                    Name = user.Name,
                    Phone = user.Phone,
                    Role = user.Role
                }
            };

            return ApiResponse<AuthTokenResult>.SuccessResponse(
                result,
                "Login successful."
            );
        }
        catch (System.Exception)
        {
            return response.ErrorResponse("Failed to login");
        }
    }
    public async Task<ApiResponse<UserProfileResponse>> GetCurrentUser(string id)
    {
        var response = new ApiResponse<UserProfileResponse>();

        try
        {
            if (!ObjectId.TryParse(id, out _))
                return response.ErrorResponse("Invalid user ID.");

            var user = await _dbcontext.Users
                .Find(user => user.Id == id && user.IsActive)
                .FirstOrDefaultAsync();

            if (user is null)
                return response.ErrorResponse("User not found.");

            var userProfile = new UserProfileResponse
            {
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Role = user.Role
            };

            return ApiResponse<UserProfileResponse>.SuccessResponse(
                userProfile,
                "User profile retrieved successfully."
            );
        }
        catch (Exception)
        {
            return response.ErrorResponse("An error occurred while retrieving the user profile.");
        }
    }
    public async Task<ApiResponse<AuthTokenResult>> Refresh(string refreshToken)
    {
        var response = new ApiResponse<AuthTokenResult>();
        try
        {
            var tokenHash = _tokenService.HashToken(refreshToken);

            var storedToken = await _dbcontext.RefreshTokens
                .Find(token => token.TokenHash == tokenHash)
                .FirstOrDefaultAsync();

            if (storedToken is null)
                return response.ErrorResponse("Invalid or expired refresh token.");

            if (!storedToken.IsActive)
            {
                if (!string.IsNullOrEmpty(storedToken.ReplacedByTokenId))
                {
                    var revocationTime = DateTime.UtcNow;

                    var activeTokensFilter = Builders<RefreshToken>.Filter.Eq(
                        token => token.UserId, storedToken.UserId
                    ) & Builders<RefreshToken>.Filter.Eq(
                        token => token.RevokedAt, (DateTime?)null
                    ) & Builders<RefreshToken>.Filter.Gt(
                        token => token.ExpiresAt, revocationTime
                    );

                    var revokeAllUpdate = Builders<RefreshToken>.Update
                        .Set(token => token.RevokedAt, revocationTime);

                    await _dbcontext.RefreshTokens.UpdateManyAsync(
                        activeTokensFilter,
                        revokeAllUpdate
                    );
                }

                return response.ErrorResponse("Refresh token has already been used.");
            }

            var user = await _dbcontext.Users
                .Find(user => user.Id == storedToken.UserId)
                .FirstOrDefaultAsync();

            if (user is null || !user.IsActive)
            {
                var revokeInactiveUser = Builders<RefreshToken>.Filter.Eq(
                    token => token.Id, storedToken.Id
                ) & Builders<RefreshToken>.Filter.Eq(
                    token => token.RevokedAt, (DateTime?)null
                );

                var update = Builders<RefreshToken>.Update
                    .Set(token => token.RevokedAt, DateTime.UtcNow);

                await _dbcontext.RefreshTokens.UpdateOneAsync(
                    revokeInactiveUser,
                    update
                );

                return response.ErrorResponse("User account is inactive or unavailable.");
            }

            var now = DateTime.UtcNow;

            var revokeFilters = Builders<RefreshToken>.Filter.Eq(
                token => token.Id, storedToken.Id
            ) & Builders<RefreshToken>.Filter.Eq(
                token => token.RevokedAt, (DateTime?)null
            ) & Builders<RefreshToken>.Filter.Gt(
                token => token.ExpiresAt, now
            );

            var newAccessToken = _tokenService.GenerateToken(user);
            var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSetting.ExpirationMinutes
            );

            var newRefreshToken = _tokenService.CreateRefreshToken();
            var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(
                _jwtSetting.RefreshTokenExpirationDays
            );

            var newRefreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokenService.HashToken(newRefreshToken),
                ExpiresAt = refreshTokenExpiresAt
            };

            await _dbcontext.RefreshTokens.InsertOneAsync(newRefreshTokenEntity);

            var revokeUpdate = Builders<RefreshToken>.Update
                .Set(token => token.RevokedAt, now)
                .Set(token => token.ReplacedByTokenId, newRefreshTokenEntity.Id);

            var revokeResult = await _dbcontext.RefreshTokens.UpdateOneAsync(
                revokeFilters,
                revokeUpdate
            );

            if (!revokeResult.IsAcknowledged || revokeResult.ModifiedCount != 1)
            {
                var cleanupFilter = Builders<RefreshToken>.Filter.Eq(
                    token => token.Id, newRefreshTokenEntity.Id
                );

                var cleanupUpdate = Builders<RefreshToken>.Update
                    .Set(token => token.RevokedAt, DateTime.UtcNow);

                await _dbcontext.RefreshTokens.UpdateOneAsync(
                    cleanupFilter,
                    cleanupUpdate
                );

                return response.ErrorResponse("Refresh token could not be renewed.");
            }

            var result = new AuthTokenResult
            {
                AccessToken = newAccessToken,
                AccessTokenExpiresAt = accessTokenExpiresAt,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAt = refreshTokenExpiresAt,
                User = new UserProfileResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Phone = user.Phone,
                    Role = user.Role
                }
            };

            return ApiResponse<AuthTokenResult>.SuccessResponse(
                result,
                "Token refreshed successfully."
            );
        }
        catch (Exception)
        {
            return response.ErrorResponse("An error occurred while refreshing the token.");
        }
    }
    public async Task<ApiResponse<object>> UpdateUser(string id, UpdateProfileRequest request)
    {
        var response = new ApiResponse<object>();
        try
        {
            if (!ObjectId.TryParse(id, out _))
                return response.ErrorResponse("Invalid user ID.");
            var phone = request.Phone.Trim();

            if (!Regex.IsMatch(phone, "^[6-9][0-9]{9}$"))
                return response.ErrorResponse("Please enter a valid 10-digit Indian mobile number.");

            var normalizedPhone = "+91" + phone; var phoneAlreadyUsed = await _dbcontext.Users
                            .Find(existingUser =>
                                existingUser.Phone == normalizedPhone &&
                                existingUser.Id != id)
                            .AnyAsync();
            if (phoneAlreadyUsed)
                return response.ErrorResponse("This phone number is already registered.");
            var user = await _dbcontext.Users
                .Find(existingUser => existingUser.Id == id)
                .FirstOrDefaultAsync();
            if (user is null || !user.IsActive || user.IsDeleted)
                return response.ErrorResponse("User not found or inactive.");
            user.Name = request.Name.Trim();
            user.Phone = normalizedPhone;
            var result = await _dbcontext.Users.ReplaceOneAsync(
                existingUser => existingUser.Id == id,
                user
            );
            if (!result.IsAcknowledged || result.MatchedCount != 1)
                return response.ErrorResponse("Failed to update profile.");
            return ApiResponse<object>.SuccessResponse(null, "Profile updated successfully.");
        }
        catch (Exception)
        {
            return response.ErrorResponse("An error occurred while updating the profile.");
        }
    }
    public async Task<ApiResponse<object>> DeactivateUser(string id)
    {
        var response = new ApiResponse<object>();
        try
        {
            if (!ObjectId.TryParse(id, out _))
                return response.ErrorResponse("Invalid user ID.");
            var filter = Builders<User>.Filter.Eq(
                user => user.Id, id
            ) & Builders<User>.Filter.Eq(
                user => user.IsActive, true
            );
            var update = Builders<User>.Update
                .Set(user => user.IsActive, false);
            var result = await _dbcontext.Users.UpdateOneAsync(filter, update);
            if (!result.IsAcknowledged || result.MatchedCount != 1)
                return response.ErrorResponse("User not found or already deactivated.");
            return ApiResponse<object>.SuccessResponse(null, "Account deactivated successfully.");
        }
        catch (Exception)
        {
            return response.ErrorResponse("An error occurred while deactivating the account.");
        }
    }

    public async Task<ApiResponse<object>> ChangePasswordAsync(string id, ChangePasswordRequest request)
    {
        var response = new ApiResponse<object>();

        try
        {
            if (!ObjectId.TryParse(id, out _))
                return response.ErrorResponse("Invalid user ID.");

            var user = await _dbcontext.Users
                .Find(u => u.Id == id && u.IsActive && !u.IsDeleted)
                .FirstOrDefaultAsync();

            if (user is null)
                return response.ErrorResponse("User not found or inactive.");

            var isCurrentPasswordValid = _passwordService.VerifyPassword(
                user,
                request.CurrentPassword,
                user.PasswordHash
            );

            if (!isCurrentPasswordValid)
                return response.ErrorResponse("Current password is incorrect.");

            if (_passwordService.VerifyPassword(
                user,
                request.NewPassword,
                user.PasswordHash))
            {
                return response.ErrorResponse("New password must be different from the current password.");
            }

            var newPasswordHash = _passwordService.HashPassword(user, request.NewPassword);

            var filter = Builders<User>.Filter.And(
                Builders<User>.Filter.Eq(u => u.Id, user.Id),
                Builders<User>.Filter.Eq(u => u.PasswordHash, user.PasswordHash)
            );

            var update = Builders<User>.Update
                .Set(u => u.PasswordHash, newPasswordHash);

            var result = await _dbcontext.Users.UpdateOneAsync(filter, update);

            if (result.ModifiedCount != 1)
                return response.ErrorResponse("Password could not be updated. Please try again.");

            return ApiResponse<object>.SuccessResponse(null, "Password changed successfully.");
        }
        catch (Exception)
        {
            return response.ErrorResponse("An error occurred while changing the password.");
        }
    }
    public async Task<ApiResponse<object>> Logout(string request)
    {
        var response = new ApiResponse<object>();

        try
        {
            if (string.IsNullOrWhiteSpace(request))
                return response.ErrorResponse("Refresh token is required.");

            var tokenHash = _tokenService.HashToken(request);
            var now = DateTime.UtcNow;

            var filters = Builders<RefreshToken>.Filter.Eq(
                token => token.TokenHash, tokenHash
            ) & Builders<RefreshToken>.Filter.Eq(
                token => token.RevokedAt, (DateTime?)null
            ) & Builders<RefreshToken>.Filter.Gt(
                token => token.ExpiresAt, now
            );

            var update = Builders<RefreshToken>.Update
                .Set(token => token.RevokedAt, now);

            var result = await _dbcontext.RefreshTokens.UpdateOneAsync(filters, update);

            if (!result.IsAcknowledged || result.MatchedCount != 1)
                return response.ErrorResponse("Refresh token is invalid or already revoked.");

            return ApiResponse<object>.SuccessResponse(null, "Logged out successfully.");
        }
        catch (Exception)
        {
            return response.ErrorResponse("An error occurred while logging out.");
        }
    }
}