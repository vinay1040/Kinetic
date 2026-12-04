using backend.Models.DTOs;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private const string AccessTokenCookieName = "kinetic_access_token";
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }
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
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var registered = await _authService.Register(request);
        if (!registered)
        {
            return Conflict("A user with this email already exists");
        }
        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.Login(request);

        if (result is null)
        {
            return Unauthorized("Invalid email or password");
        }
        SetRefreshTokenToCookie(result);
        SetAccessTokenCookie(result);

        var response = new LoginResponse
        {
            AccessToken = result.AccessToken,
            RefreshToken = result.RefreshToken,
            AccessTokenExpiresAt = result.AccessTokenExpiresAt,
            RefreshTokenExpiresAt = result.RefreshTokenExpiresAt,
            User = result.User
        };
        return Ok(response);
    }
    [HttpGet("me")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var user = await _authService.GetCurrentUser(userId);

        if (user is null)
        {
            return NotFound(new
            {
                message = "User not found"
            });
        }
        return Ok(user);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        if (!Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshRequest))
        {
            return Unauthorized(new
            {
                message = "Refresh token is missing."
            });
        }
        var result = await _authService.Refresh(refreshRequest);
        if (result is null)
        {
            ClearRefreshTokenCookie();
            return Unauthorized(new
            {
                message = "Invalid or exxpired refresh token"
            });
        }
        SetRefreshTokenToCookie(result);
        SetAccessTokenCookie(result);
        var response = new LoginResponse
        {
            AccessToken = result.AccessToken,
            RefreshToken = result.RefreshToken,
            AccessTokenExpiresAt = result.AccessTokenExpiresAt,
            RefreshTokenExpiresAt = result.RefreshTokenExpiresAt,
            User = result.User,
        };
        return Ok(response);
    }

    [HttpPost("updateProfile")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }
        var updated = await _authService.UpdateUser(userId, request);
        if (!updated) return BadRequest("Profile could not be updated.Check whether the email is already in use.");
        return Ok("Profile updated");
    }
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshToken)
        && !string.IsNullOrWhiteSpace(refreshToken))
        {
            await _authService.Logout(refreshToken);
        }
        ClearRefreshTokenCookie();
        ClearAccessTokenCookie();

        return NoContent();
    }

    [HttpPost("account/deactivate")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<IActionResult> DeactivateAccount()
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId) ||
            !MongoDB.Bson.ObjectId.TryParse(userId, out _))
        {
            return Unauthorized();
        }

        var deactivated = await _authService.DeactivateUser(userId);

        if (!deactivated)
        {
            return NotFound(new
            {
                message = "Active account not found"
            });
        }

        return NoContent();
    }

    [HttpPut("change-password")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<IActionResult> ChangePassword(
    [FromBody] ChangePasswordRequest request)
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var changed = await _authService.ChangePasswordAsync(
                userId,
                request
            );

            if (!changed)
            {
                return BadRequest(new
                {
                    message = "Current password is incorrect or account was not found."
                });
            }

            return Ok(new
            {
                message = "Password changed successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}
