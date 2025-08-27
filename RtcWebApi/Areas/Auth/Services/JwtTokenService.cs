using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RtcWebApi.Areas.Auth.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RtcWebApi.Areas.Auth.Services
{
    public class JwtTokenService
    {
        private readonly string authority;
        private readonly SymmetricSecurityKey securityKey;
        private readonly IConfiguration configuration;

        public JwtTokenService(string authority, SymmetricSecurityKey securityKey, IConfiguration configuration)
        {
            this.authority = authority;
            this.securityKey = securityKey;
            this.configuration = configuration;
        }

        public string GenerateAccessToken(User user, IList<string> roles)
        {
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? user.Email ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim("userId", user.Id.ToString()),
                new Claim("twoFactorEnabled", user.TwoFactorEnabled.ToString()),
                new Claim("firstName", user.FirstName ?? ""),
                new Claim("lastName", user.LastName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

            // Add roles to claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenExpirationMinutes = int.Parse(configuration["JwtOptions:AccessTokenExpirationMinutes"] ?? "60"); // Increased to 60 minutes for testing

            var token = new JwtSecurityToken(
                issuer: authority,
                audience: authority,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(tokenExpirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey,
                ValidateLifetime = false // We want to get the principal from expired token
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            return principal;
        }

        public bool ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                // Remove quotes if present
                var cleanToken = token.Trim();
                if (cleanToken.StartsWith("\"") && cleanToken.EndsWith("\""))
                {
                    cleanToken = cleanToken.Substring(1, cleanToken.Length - 2);
                }

                tokenHandler.ValidateToken(cleanToken, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateIssuer = true,
                    ValidIssuer = authority,
                    ValidateAudience = true,
                    ValidAudience = authority,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public DateTime GetTokenExpirationTime(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            // Remove quotes if present
            var cleanToken = token.Trim();
            if (cleanToken.StartsWith("\"") && cleanToken.EndsWith("\""))
            {
                cleanToken = cleanToken.Substring(1, cleanToken.Length - 2);
            }

            var jwtToken = tokenHandler.ReadJwtToken(cleanToken);
            return jwtToken.ValidTo;
        }
    }
}
