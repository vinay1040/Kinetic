using backend.Models.DTOs;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using backend.DTOs.Common;
namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }
    private const string AccessTokenCookieName = "kinetic_access_token";
    private const string RefreshTokenCookieName = "kinetic_refresh_token";
    private void SetRefreshTokenToCookie(AuthTokenResult result)
    {
        var cookieOption = new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/api/auth",
            Expires = new DateTimeOffset(result.RefreshTokenExpiresAt)
        };
        Response.Cookies.Append(
            RefreshTokenCookieName,
            result.RefreshToken,
            cookieOption
        );
    }
    private void SetAccessTokenCookie(AuthTokenResult result)
    {
        Response.Cookies.Append(AccessTokenCookieName, result.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = new DateTimeOffset(result.AccessTokenExpiresAt)
        });
    }
    private void ClearAccessTokenCookie() => Response.Cookies.Delete(
        AccessTokenCookieName,
        new CookieOptions { HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Lax, Path = "/" });
    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(RefreshTokenCookieName,
        new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/api/auth"
        });
    }
    [HttpPost("register")]
    public async Task<ApiResponse<object>> Register(RegisterRequest request)
    {
        return await _authService.Register(request);
    }

    [HttpPost("login")]
    public async Task<ApiResponse<LoginResponse>> Login(LoginRequest request)
    {
        var result = await _authService.Login(request);

        if (!result.Success || result.Data is null)
        {
            return ApiResponse<LoginResponse>.FailureResponse(result.Message);
        }

        var tokenResult = result.Data;

        SetRefreshTokenToCookie(tokenResult);
        SetAccessTokenCookie(tokenResult);

        var response = new LoginResponse
        {
            AccessToken = tokenResult.AccessToken,
            RefreshToken = tokenResult.RefreshToken,
            AccessTokenExpiresAt = tokenResult.AccessTokenExpiresAt,
            RefreshTokenExpiresAt = tokenResult.RefreshTokenExpiresAt,
            User = tokenResult.User
        };

        return ApiResponse<LoginResponse>.SuccessResponse(
            response,
            "Login successful."
        );
    }
    [HttpGet("me")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<ApiResponse<UserProfileResponse>> GetCurrentUser()
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            return ApiResponse<UserProfileResponse>.FailureResponse(
                "User ID not found in authentication token."
            );
        }
        return await _authService.GetCurrentUser(userId);
    }
    [HttpPost("refresh")]
    public async Task<ApiResponse<LoginResponse>> Refresh()
    {
        if (!Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshRequest)
            || string.IsNullOrWhiteSpace(refreshRequest))
        {
            return ApiResponse<LoginResponse>.FailureResponse(
                "Refresh token is missing."
            );
        }
        var result = await _authService.Refresh(refreshRequest);
        if (!result.Success || result.Data is null)
        {
            ClearRefreshTokenCookie();
            return ApiResponse<LoginResponse>.FailureResponse(result.Message);
        }
        var tokenResult = result.Data;
        SetRefreshTokenToCookie(tokenResult);
        SetAccessTokenCookie(tokenResult);
        var response = new LoginResponse
        {
            AccessToken = tokenResult.AccessToken,
            RefreshToken = tokenResult.RefreshToken,
            AccessTokenExpiresAt = tokenResult.AccessTokenExpiresAt,
            RefreshTokenExpiresAt = tokenResult.RefreshTokenExpiresAt,
            User = tokenResult.User
        };
        return ApiResponse<LoginResponse>.SuccessResponse(
            response,
            "Token refreshed successfully."
        );
    }
    [HttpPost("updateProfile")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<ApiResponse<object>> UpdateProfile(UpdateProfileRequest request)
    {
        var userId = User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<object>.FailureResponse("User ID not found in authentication token.");
        return await _authService.UpdateUser(userId, request);
    }
    [HttpPost("logout")]
    public async Task<ApiResponse<object>> Logout()
    {
        if (!Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshToken)
            || string.IsNullOrWhiteSpace(refreshToken))
        {
            ClearRefreshTokenCookie();
            ClearAccessTokenCookie();

            return ApiResponse<object>.FailureResponse("Refresh token is missing.");
        }

        var response = await _authService.Logout(refreshToken);

        ClearRefreshTokenCookie();
        ClearAccessTokenCookie();

        return response;
    }

    [HttpPost("account/deactivate")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<ApiResponse<object>> DeactivateAccount()
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<object>.FailureResponse("User ID not found in authentication token.");

        var response = await _authService.DeactivateUser(userId);

        if (response.Success)
        {
            ClearRefreshTokenCookie();
            ClearAccessTokenCookie();
        }

        return response;
    }
    [HttpPost("change-password")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<ApiResponse<object>> ChangePassword(ChangePasswordRequest request)
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<object>.FailureResponse("User ID not found in authentication token.");

        return await _authService.ChangePasswordAsync(userId, request);
    }
}
