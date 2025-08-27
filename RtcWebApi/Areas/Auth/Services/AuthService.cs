using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Auth.Data;
using RtcWebApi.Areas.Auth.Models;
using RtcWebApi.Data;
using System.Security.Claims;

namespace RtcWebApi.Areas.Auth.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(UserLoginDto loginDto, string? ipAddress = null, string? userAgent = null);
        Task<AuthResponseDto> RegisterAsync(UserRegisterDto registerDto);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task<bool> LogoutAsync(string refreshToken);
        Task<TwoFactorSetupDto> SetupTwoFactorAsync(int userId);
        Task<bool> EnableTwoFactorAsync(int userId, string code);
        Task<bool> DisableTwoFactorAsync(int userId, string code);
        Task<bool> ValidateTwoFactorAsync(int userId, string code);
        Task<AuthResponseDto> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
        Task<UserDto?> GetUserProfileAsync(int userId);
        Task<bool> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto);
        Task<bool> IsEmailConfirmedAsync(string email);
        Task<bool> ConfirmEmailAsync(string email, string token);
        Task<int> CleanupExpiredRefreshTokens();
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly SignInManager<User> _signInManager;
        private readonly JwtTokenService _jwtTokenService;
        private readonly ITwoFactorService _twoFactorService;
        private readonly RtcWebApiDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            SignInManager<User> signInManager,
            JwtTokenService jwtTokenService,
            ITwoFactorService twoFactorService,
            RtcWebApiDbContext context,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _twoFactorService = twoFactorService;
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<AuthResponseDto> LoginAsync(UserLoginDto loginDto, string? ipAddress = null, string? userAgent = null)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !user.IsActive)
            {
                await LogLoginAttempt(loginDto.Email, false, ipAddress, userAgent, "Invalid email or inactive user");
                return new AuthResponseDto { Success = false, Message = "Invalid email or password" };
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, true);

            if (!result.Succeeded)
            {
                await LogLoginAttempt(user.Id, false, ipAddress, userAgent, "Invalid password");
                return new AuthResponseDto { Success = false, Message = "Invalid email or password" };
            }

            if (result.RequiresTwoFactor)
            {
                if (string.IsNullOrEmpty(loginDto.TwoFactorCode))
                {
                    await LogLoginAttempt(user.Id, false, ipAddress, userAgent, "2FA code required");
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Two-factor authentication code required",
                        RequiresTwoFactor = true
                    };
                }

                var isValidCode = _twoFactorService.ValidateTwoFactorCode(user.TwoFactorSecret!, loginDto.TwoFactorCode);
                if (!isValidCode)
                {
                    await LogLoginAttempt(user.Id, false, ipAddress, userAgent, "Invalid 2FA code");
                    return new AuthResponseDto { Success = false, Message = "Invalid two-factor authentication code" };
                }
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            await LogLoginAttempt(user.Id, true, ipAddress, userAgent, "Login successful");

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtTokenService.GenerateAccessToken(user, roles);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            // Store refresh token (in production, use a separate table or Redis)
            await StoreRefreshToken(user.Id, refreshToken);

            return new AuthResponseDto
            {
                Success = true,
                Token = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["JwtOptions:AccessTokenExpirationMinutes"] ?? "15")),
                User = await MapToUserDto(user, roles)
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(UserRegisterDto registerDto)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new AuthResponseDto { Success = false, Message = "Email already registered" };
            }

            var user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                EmailConfirmed = false, // Require email confirmation
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(", ", result.Errors.Select(e => e.Description))
                };
            }

            // Add default role - create if it doesn't exist
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new Role { Name = "User", NormalizedName = "USER" });
            }
            await _userManager.AddToRoleAsync(user, "User");

            // Send email confirmation (implement email service)
            // await SendEmailConfirmationAsync(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Registration successful. Please check your email to confirm your account."
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                return new AuthResponseDto { Success = false, Message = "Refresh token is required" };
            }

            // Clean the refresh token (remove quotes if present)
            var cleanRefreshToken = refreshToken.Trim();
            if (cleanRefreshToken.StartsWith("\"") && cleanRefreshToken.EndsWith("\""))
            {
                cleanRefreshToken = cleanRefreshToken.Substring(1, cleanRefreshToken.Length - 2);
            }

            // Validate refresh token from database
            var userId = await GetUserIdFromRefreshToken(cleanRefreshToken);
            if (userId == null)
            {
                return new AuthResponseDto { Success = false, Message = "Invalid or expired refresh token" };
            }

            // Get user
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return new AuthResponseDto { Success = false, Message = "User not found" };
            }

            // Generate new tokens
            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = _jwtTokenService.GenerateAccessToken(user, roles);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

            // Update refresh token in database
            await UpdateRefreshToken(userId.Value, cleanRefreshToken, newRefreshToken);

            return new AuthResponseDto
            {
                Success = true,
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                Message = "Token refreshed successfully"
            };
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            // Clean the refresh token (remove quotes if present)
            var cleanRefreshToken = refreshToken.Trim();
            if (cleanRefreshToken.StartsWith("\"") && cleanRefreshToken.EndsWith("\""))
            {
                cleanRefreshToken = cleanRefreshToken.Substring(1, cleanRefreshToken.Length - 2);
            }

            // In production, invalidate refresh token in database/Redis
            return await InvalidateRefreshToken(cleanRefreshToken);
        }

        public async Task<TwoFactorSetupDto> SetupTwoFactorAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            return _twoFactorService.GenerateTwoFactorSetup(user);
        }

        public async Task<bool> EnableTwoFactorAsync(int userId, string code)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return false;
            }

            // Validate the code with the temporary secret
            var setupDto = _twoFactorService.GenerateTwoFactorSetup(user);
            if (!_twoFactorService.ValidateTwoFactorCode(setupDto.SecretKey, code))
            {
                return false;
            }

            user.TwoFactorSecret = setupDto.SecretKey;
            user.TwoFactorEnabled = true;
            user.TwoFactorSetupDate = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DisableTwoFactorAsync(int userId, string code)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null || !user.TwoFactorEnabled)
            {
                return false;
            }

            if (!_twoFactorService.ValidateTwoFactorCode(user.TwoFactorSecret!, code))
            {
                return false;
            }

            user.TwoFactorSecret = null;
            user.TwoFactorEnabled = false;
            user.TwoFactorSetupDate = null;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> ValidateTwoFactorAsync(int userId, string code)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null || !user.TwoFactorEnabled)
            {
                return false;
            }

            return _twoFactorService.ValidateTwoFactorCode(user.TwoFactorSecret!, code);
        }

        public async Task<AuthResponseDto> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return new AuthResponseDto { Success = false, Message = "User not found" };
            }

            var result = await _userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);

            return new AuthResponseDto
            {
                Success = result.Succeeded,
                Message = result.Succeeded ? "Password changed successfully" : string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            var user = await _userManager.FindByEmailAsync(forgotPasswordDto.Email);
            if (user == null)
            {
                return true; // Don't reveal if email exists
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            // Send email with reset token (implement email service)
            // await SendPasswordResetEmailAsync(user, token);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email);
            if (user == null)
            {
                return false;
            }

            var result = await _userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.NewPassword);
            return result.Succeeded;
        }

        public async Task<UserDto?> GetUserProfileAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);
            return await MapToUserDto(user, roles);
        }

        public async Task<bool> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(updateProfileDto.FirstName))
                user.FirstName = updateProfileDto.FirstName;

            if (!string.IsNullOrEmpty(updateProfileDto.LastName))
                user.LastName = updateProfileDto.LastName;

            if (!string.IsNullOrEmpty(updateProfileDto.UserName))
                user.UserName = updateProfileDto.UserName;

            if (!string.IsNullOrEmpty(updateProfileDto.ProfilePicture))
                user.ProfilePicture = updateProfileDto.ProfilePicture;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> IsEmailConfirmedAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user?.EmailConfirmed ?? false;
        }

        public async Task<bool> ConfirmEmailAsync(string email, string token)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded;
        }

        private async Task<UserDto> MapToUserDto(User user, IList<string> roles)
        {
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName,
                TwoFactorEnabled = user.TwoFactorEnabled,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                IsActive = user.IsActive,
                ProfilePicture = user.ProfilePicture,
                Roles = roles.ToList()
            };
        }

        private async Task LogLoginAttempt(int userId, bool isSuccessful, string? ipAddress, string? userAgent, string? failureReason = null)
        {
            var loginInfo = new UserLoginHistory
            {
                UserId = userId,
                LoginTime = DateTime.UtcNow,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                IsSuccessful = isSuccessful,
                FailureReason = failureReason
            };

            _context.Set<UserLoginHistory>().Add(loginInfo);
            await _context.SaveChangesAsync();
        }

        private async Task LogLoginAttempt(string email, bool isSuccessful, string? ipAddress, string? userAgent, string? failureReason = null)
        {
            // For failed login attempts where we don't have a user ID
            var loginInfo = new UserLoginHistory
            {
                UserId = -1, // Use -1 to indicate unknown user
                LoginTime = DateTime.UtcNow,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                IsSuccessful = isSuccessful,
                FailureReason = failureReason
            };

            _context.Set<UserLoginHistory>().Add(loginInfo);
            await _context.SaveChangesAsync();
        }

        // Store refresh token in database
        private async Task StoreRefreshToken(int userId, string refreshToken)
        {
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddDays(7), // 7 days expiration
                CreatedAt = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();
        }

        private async Task<int?> GetUserIdFromRefreshToken(string refreshToken)
        {
            try
            {
                // Find the refresh token in the database
                var refreshTokenEntity = await _context.RefreshTokens
                    .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

                if (refreshTokenEntity == null)
                {
                    return null;
                }

                // Check if token is expired
                if (refreshTokenEntity.IsExpired)
                {
                    // Mark as revoked
                    refreshTokenEntity.RevokedAt = DateTime.UtcNow;
                    refreshTokenEntity.ReasonRevoked = "Token expired";
                    await _context.SaveChangesAsync();
                    return null;
                }

                // Check if token is revoked
                if (refreshTokenEntity.IsRevoked)
                {
                    return null;
                }

                return refreshTokenEntity.UserId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user ID from refresh token");
                return null;
            }
        }

        private async Task UpdateRefreshToken(int userId, string oldRefreshToken, string newRefreshToken)
        {
            // Revoke the old refresh token
            var oldTokenEntity = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == oldRefreshToken);

            if (oldTokenEntity != null)
            {
                oldTokenEntity.RevokedAt = DateTime.UtcNow;
                oldTokenEntity.ReasonRevoked = "Replaced by new token";
                oldTokenEntity.ReplacedByToken = newRefreshToken;
            }

            // Store the new refresh token
            var newRefreshTokenEntity = new RefreshToken
            {
                Token = newRefreshToken,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddDays(7), // 7 days expiration
                CreatedAt = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(newRefreshTokenEntity);
            await _context.SaveChangesAsync();
        }

        private async Task<bool> InvalidateRefreshToken(string refreshToken)
        {
            var refreshTokenEntity = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (refreshTokenEntity != null)
            {
                refreshTokenEntity.RevokedAt = DateTime.UtcNow;
                refreshTokenEntity.ReasonRevoked = "User logout";
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        // Cleanup expired refresh tokens (can be called periodically)
        public async Task<int> CleanupExpiredRefreshTokens()
        {
            var expiredTokens = await _context.RefreshTokens
                .Where(rt => rt.ExpiresAt < DateTime.UtcNow && rt.RevokedAt == null)
                .ToListAsync();

            foreach (var token in expiredTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.ReasonRevoked = "Auto cleanup - expired";
            }

            await _context.SaveChangesAsync();
            return expiredTokens.Count;
        }
    }
}
