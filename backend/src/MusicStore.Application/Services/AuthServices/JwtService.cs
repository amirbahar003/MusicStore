
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MusicStore.Application.Interface.Auth.Services;
using MusicStore.Application.Setting;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Services.AuthServices
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }
        public string GenerateToken(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            var secretKey = _jwtSettings.SecretKey;
            var issuer = _jwtSettings.Issuer;
            var audience = _jwtSettings.Audience;
            var expiryMinutes = _jwtSettings.ExpiryMinutes;

            if (string.IsNullOrWhiteSpace(secretKey))
                throw new InvalidOperationException(
                    "JWT secret key is not configured.");

            if (string.IsNullOrWhiteSpace(issuer))
                throw new InvalidOperationException(
                    "JWT issuer is not configured.");

            if (string.IsNullOrWhiteSpace(audience))
                throw new InvalidOperationException(
                    "JWT audience is not configured.");

            if (expiryMinutes <= 0)
                throw new InvalidOperationException(
                    "JWT expiry minutes must be greater than zero.");

            var keyBytes = Convert.FromBase64String(secretKey);

            if (keyBytes.Length < 32)
                throw new InvalidOperationException(
                    "JWT secret key must be at least 32 bytes.");

            var key = new SymmetricSecurityKey(keyBytes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name,
                    $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials);

            var tokenHandler = new JwtSecurityTokenHandler();

            return tokenHandler.WriteToken(token);
        }
    }
}
