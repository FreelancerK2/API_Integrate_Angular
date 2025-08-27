using RtcWebApi.Areas.Auth.Models;
using RtcWebApi.Areas.Auth.Data;

namespace RtcWebApi.Areas.Auth.Services
{
    public interface ITwoFactorService
    {
        TwoFactorSetupDto GenerateTwoFactorSetup(User user, string issuer = "RTC Web API");
        bool ValidateTwoFactorCode(string secretKey, string code);
        string GenerateSecretKey();
        string GenerateQrCodeUrl(string secretKey, string email, string issuer = "RTC Web API");
        string GenerateManualEntryKey(string secretKey, string email, string issuer = "RTC Web API");
    }

    public class TwoFactorService : ITwoFactorService
    {
        private readonly ITotpService _totpService;
        private readonly IConfiguration configuration;

        public TwoFactorService(ITotpService totpService, IConfiguration configuration)
        {
            _totpService = totpService;
            this.configuration = configuration;
        }

        public TwoFactorSetupDto GenerateTwoFactorSetup(User user, string issuer = "RTC Web API")
        {
            var secretKey = GenerateSecretKey();
            var qrCodeUrl = GenerateQrCodeUrl(secretKey, user.Email ?? "", issuer);
            var manualEntryKey = GenerateManualEntryKey(secretKey, user.Email ?? "", issuer);

            return new TwoFactorSetupDto
            {
                SecretKey = secretKey,
                QrCodeUrl = qrCodeUrl,
                ManualEntryKey = manualEntryKey
            };
        }

        public bool ValidateTwoFactorCode(string secretKey, string code)
        {
            try
            {
                return _totpService.ValidateCode(secretKey, code);
            }
            catch
            {
                return false;
            }
        }

        public string GenerateSecretKey()
        {
            return _totpService.GenerateSecretKey();
        }

        public string GenerateQrCodeUrl(string secretKey, string email, string issuer = "RTC Web API")
        {
            return _totpService.GenerateQrCodeUrl(secretKey, email, issuer);
        }

        public string GenerateManualEntryKey(string secretKey, string email, string issuer = "RTC Web API")
        {
            return _totpService.GenerateManualEntryKey(secretKey, email, issuer);
        }
    }
}
