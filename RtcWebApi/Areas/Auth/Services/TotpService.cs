using QRCoder;
using System.Security.Cryptography;
using System.Text;

namespace RtcWebApi.Areas.Auth.Services
{
    public interface ITotpService
    {
        string GenerateSecretKey();
        string GenerateQrCodeUrl(string secretKey, string email, string issuer = "RTC Web API");
        string GenerateManualEntryKey(string secretKey, string email, string issuer = "RTC Web API");
        bool ValidateCode(string secretKey, string code, int window = 1);
        string GenerateCode(string secretKey);
    }

    public class TotpService : ITotpService
    {
        private const int Digits = 6;
        private const int Period = 30; // 30 seconds

        public string GenerateSecretKey()
        {
            var key = new byte[20]; // 160 bits for TOTP
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(key);
            }
            return key.ToBase32String();
        }

        public string GenerateQrCodeUrl(string secretKey, string email, string issuer = "RTC Web API")
        {
            var otpauthUrl = $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(email)}?secret={secretKey}&issuer={Uri.EscapeDataString(issuer)}&algorithm=SHA1&digits={Digits}&period={Period}";
            return otpauthUrl;
        }

        public string GenerateManualEntryKey(string secretKey, string email, string issuer = "RTC Web API")
        {
            return $"{issuer}:{email}";
        }

        public bool ValidateCode(string secretKey, string code, int window = 1)
        {
            if (string.IsNullOrEmpty(code) || code.Length != Digits)
                return false;

            var currentCode = GenerateCode(secretKey);
            if (code == currentCode)
                return true;

            // Check previous and next windows for clock skew tolerance
            for (int i = 1; i <= window; i++)
            {
                var previousCode = GenerateCode(secretKey, -i);
                var nextCode = GenerateCode(secretKey, i);

                if (code == previousCode || code == nextCode)
                    return true;
            }

            return false;
        }

        public string GenerateCode(string secretKey)
        {
            return GenerateCode(secretKey, 0);
        }

        public string GenerateCode(string secretKey, int offset = 0)
        {
            var key = secretKey.FromBase32String();
            var time = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / Period + offset;
            var timeBytes = BitConverter.GetBytes(time);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(timeBytes);

            using var hmac = new HMACSHA1(key);
            var hash = hmac.ComputeHash(timeBytes);

            var offset2 = hash[^1] & 0xf;
            var binary = ((hash[offset2] & 0x7f) << 24) |
                        ((hash[offset2 + 1] & 0xff) << 16) |
                        ((hash[offset2 + 2] & 0xff) << 8) |
                        (hash[offset2 + 3] & 0xff);

            var otp = binary % (int)Math.Pow(10, Digits);
            return otp.ToString().PadLeft(Digits, '0');
        }
    }

    public static class Base32Extensions
    {
        private static readonly string Base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

        public static byte[] FromBase32String(this string input)
        {
            input = input.ToUpper().Replace(" ", "");
            var bits = 0;
            var value = 0;
            var result = new List<byte>();

            foreach (var c in input)
            {
                var index = Base32Chars.IndexOf(c);
                if (index == -1)
                    throw new ArgumentException("Invalid Base32 character");

                value = (value << 5) | index;
                bits += 5;

                if (bits >= 8)
                {
                    result.Add((byte)(value >> (bits - 8)));
                    bits -= 8;
                }
            }

            return result.ToArray();
        }

        public static string ToBase32String(this byte[] input)
        {
            if (input.Length == 0)
                return string.Empty;

            var bits = 0;
            var value = 0;
            var result = new StringBuilder();

            foreach (var b in input)
            {
                value = (value << 8) | b;
                bits += 8;

                while (bits >= 5)
                {
                    result.Append(Base32Chars[(value >> (bits - 5)) & 31]);
                    bits -= 5;
                }
            }

            if (bits > 0)
            {
                result.Append(Base32Chars[(value << (5 - bits)) & 31]);
            }

            return result.ToString();
        }
    }
}
