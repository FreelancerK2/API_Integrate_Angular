using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RtcWebApi.Areas.Auth.Data;
using RtcWebApi.Areas.Auth.Services;
using System.Security.Claims;

namespace RtcWebApi.Areas.Auth.Controllers
{
    [Area("Auth")]
    [ApiController]
    [Route("api/[area]/[controller]")]
    [ApiExplorerSettings(GroupName = "Core API")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Register a new user account
        /// </summary>
        /// <param name="registerDto">User registration information</param>
        /// <returns>Registration result</returns>
        [HttpPost("register")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Authentication")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] UserRegisterDto registerDto)
        {
            try
            {
                var result = await _authService.RegisterAsync(registerDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration");
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false,
                    Message = "An error occurred during registration"
                });
            }
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        /// <param name="loginDto">Login credentials</param>
        /// <returns>Authentication result with JWT token</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Authentication")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] UserLoginDto loginDto)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

                var result = await _authService.LoginAsync(loginDto, ipAddress, userAgent);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login");
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false,
                    Message = "An error occurred during login"
                });
            }
        }

        /// <summary>
        /// Refresh access token using refresh token
        /// </summary>
        /// <param name="refreshTokenDto">Refresh token</param>
        /// <returns>New access token</returns>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Authentication")]
        public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(refreshTokenDto.RefreshToken);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false,
                    Message = "An error occurred during token refresh"
                });
            }
        }

        /// <summary>
        /// Logout and invalidate refresh token
        /// </summary>
        /// <param name="refreshTokenDto">Refresh token to invalidate</param>
        /// <returns>Logout result</returns>
        [HttpPost("logout")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Authentication")]
        public async Task<ActionResult> Logout([FromBody] RefreshTokenDto refreshTokenDto)
        {
            try
            {
                var result = await _authService.LogoutAsync(refreshTokenDto.RefreshToken);
                return Ok(new { Success = result, Message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { Success = false, Message = "An error occurred during logout" });
            }
        }

        /// <summary>
        /// Setup two-factor authentication
        /// </summary>
        /// <returns>2FA setup information with QR code</returns>
        [HttpPost("2fa/setup")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Two-Factor Authentication")]
        public async Task<ActionResult<TwoFactorSetupDto>> SetupTwoFactor()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.SetupTwoFactorAsync(userId.Value);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during 2FA setup");
                return StatusCode(500, new { Success = false, Message = "An error occurred during 2FA setup" });
            }
        }

        /// <summary>
        /// Enable two-factor authentication
        /// </summary>
        /// <param name="verifyDto">2FA verification code</param>
        /// <returns>Enable result</returns>
        [HttpPost("2fa/enable")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Two-Factor Authentication")]
        public async Task<ActionResult> EnableTwoFactor([FromBody] TwoFactorVerifyDto verifyDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.EnableTwoFactorAsync(userId.Value, verifyDto.Code);

                if (!result)
                {
                    return BadRequest(new { Success = false, Message = "Invalid verification code" });
                }

                return Ok(new { Success = true, Message = "Two-factor authentication enabled successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during 2FA enable");
                return StatusCode(500, new { Success = false, Message = "An error occurred during 2FA enable" });
            }
        }

        /// <summary>
        /// Disable two-factor authentication
        /// </summary>
        /// <param name="verifyDto">2FA verification code</param>
        /// <returns>Disable result</returns>
        [HttpPost("2fa/disable")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Two-Factor Authentication")]
        public async Task<ActionResult> DisableTwoFactor([FromBody] TwoFactorVerifyDto verifyDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.DisableTwoFactorAsync(userId.Value, verifyDto.Code);

                if (!result)
                {
                    return BadRequest(new { Success = false, Message = "Invalid verification code" });
                }

                return Ok(new { Success = true, Message = "Two-factor authentication disabled successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during 2FA disable");
                return StatusCode(500, new { Success = false, Message = "An error occurred during 2FA disable" });
            }
        }

        /// <summary>
        /// Validate two-factor authentication code
        /// </summary>
        /// <param name="verifyDto">2FA verification code</param>
        /// <returns>Validation result</returns>
        [HttpPost("2fa/validate")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Two-Factor Authentication")]
        public async Task<ActionResult> ValidateTwoFactor([FromBody] TwoFactorVerifyDto verifyDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.ValidateTwoFactorAsync(userId.Value, verifyDto.Code);
                return Ok(new { Success = result, Message = result ? "Code is valid" : "Invalid code" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during 2FA validation");
                return StatusCode(500, new { Success = false, Message = "An error occurred during 2FA validation" });
            }
        }

        /// <summary>
        /// Change user password
        /// </summary>
        /// <param name="changePasswordDto">Password change information</param>
        /// <returns>Change result</returns>
        [HttpPost("change-password")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Password Management")]
        public async Task<ActionResult<AuthResponseDto>> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.ChangePasswordAsync(userId.Value, changePasswordDto);

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password change");
                return StatusCode(500, new AuthResponseDto
                {
                    Success = false,
                    Message = "An error occurred during password change"
                });
            }
        }

        /// <summary>
        /// Request password reset
        /// </summary>
        /// <param name="forgotPasswordDto">Email for password reset</param>
        /// <returns>Reset request result</returns>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Password Management")]
        public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                var result = await _authService.ForgotPasswordAsync(forgotPasswordDto);
                return Ok(new { Success = result, Message = "If the email exists, a password reset link has been sent" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during forgot password");
                return StatusCode(500, new { Success = false, Message = "An error occurred during password reset request" });
            }
        }

        /// <summary>
        /// Reset password with token
        /// </summary>
        /// <param name="resetPasswordDto">Password reset information</param>
        /// <returns>Reset result</returns>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Password Management")]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            try
            {
                var result = await _authService.ResetPasswordAsync(resetPasswordDto);

                if (!result)
                {
                    return BadRequest(new { Success = false, Message = "Invalid token or email" });
                }

                return Ok(new { Success = true, Message = "Password reset successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password reset");
                return StatusCode(500, new { Success = false, Message = "An error occurred during password reset" });
            }
        }

        /// <summary>
        /// Get current user profile
        /// </summary>
        /// <returns>User profile information</returns>
        [HttpGet("profile")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("User Profile")]
        public async Task<ActionResult<UserDto>> GetProfile()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var user = await _authService.GetUserProfileAsync(userId.Value);
                if (user == null)
                {
                    return NotFound();
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile");
                return StatusCode(500, new { Success = false, Message = "An error occurred while getting profile" });
            }
        }

        /// <summary>
        /// Update user profile
        /// </summary>
        /// <param name="updateProfileDto">Profile update information</param>
        /// <returns>Update result</returns>
        [HttpPut("profile")]
        [Authorize]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("User Profile")]
        public async Task<ActionResult> UpdateProfile([FromBody] UpdateProfileDto updateProfileDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.UpdateProfileAsync(userId.Value, updateProfileDto);

                if (!result)
                {
                    return BadRequest(new { Success = false, Message = "Failed to update profile" });
                }

                return Ok(new { Success = true, Message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile");
                return StatusCode(500, new { Success = false, Message = "An error occurred while updating profile" });
            }
        }

        /// <summary>
        /// Check if email is confirmed
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <returns>Email confirmation status</returns>
        [HttpGet("email-confirmed")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Email Management")]
        public async Task<ActionResult> IsEmailConfirmed([FromQuery] string email)
        {
            try
            {
                var result = await _authService.IsEmailConfirmedAsync(email);
                return Ok(new { EmailConfirmed = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking email confirmation");
                return StatusCode(500, new { Success = false, Message = "An error occurred while checking email confirmation" });
            }
        }

        /// <summary>
        /// Confirm email with token
        /// </summary>
        /// <param name="email">Email to confirm</param>
        /// <param name="token">Confirmation token</param>
        /// <returns>Confirmation result</returns>
        [HttpPost("confirm-email")]
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("Email Management")]
        public async Task<ActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token)
        {
            try
            {
                var result = await _authService.ConfirmEmailAsync(email, token);

                if (!result)
                {
                    return BadRequest(new { Success = false, Message = "Invalid confirmation token" });
                }

                return Ok(new { Success = true, Message = "Email confirmed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming email");
                return StatusCode(500, new { Success = false, Message = "An error occurred while confirming email" });
            }
        }

        /// <summary>
        /// Cleanup expired refresh tokens (Admin only)
        /// </summary>
        /// <returns>Number of tokens cleaned up</returns>
        [HttpPost("cleanup-expired-tokens")]
        [Authorize(Roles = "Admin")]
        [ApiExplorerSettings(GroupName = "Core API")]
        [Tags("System Administration")]
        public async Task<ActionResult> CleanupExpiredTokens()
        {
            try
            {
                var count = await _authService.CleanupExpiredRefreshTokens();
                return Ok(new { Success = true, Message = $"Cleaned up {count} expired refresh tokens" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired tokens");
                return StatusCode(500, new { Success = false, Message = "An error occurred while cleaning up expired tokens" });
            }
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            return null;
        }
    }
}
