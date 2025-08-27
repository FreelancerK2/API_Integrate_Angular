using Microsoft.AspNetCore.Identity;

namespace RtcWebApi.Areas.Auth.Models
{
    public class User : IdentityUser<int>
    {
        // 2FA Properties
        public string? TwoFactorSecret { get; set; }
        public DateTime? TwoFactorSetupDate { get; set; }

        // Additional user properties
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ProfilePicture { get; set; }

        // Navigation properties
        public virtual ICollection<UserLoginHistory> LoginHistory { get; set; } = new List<UserLoginHistory>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }

    public class UserLoginHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime LoginTime { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public bool IsSuccessful { get; set; }
        public string? FailureReason { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
