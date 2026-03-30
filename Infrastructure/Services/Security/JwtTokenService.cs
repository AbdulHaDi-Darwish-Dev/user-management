using System.Text;
using Application.DTOs;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using Application.Services.Security;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Infrastructure.Authentication.Jwt;

namespace Infrastructure.Services
{
    public sealed class JwtTokenService : IJwtTokenService
    {
        private readonly JwtOptions _options;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public string GenerateAccessToken(TokenRequest tokenRequest)
        {
            var key = Environment.GetEnvironmentVariable("JWT_KEY");

            if (string.IsNullOrWhiteSpace(key))
                throw new InfrastructureException("JWT_KEY not set!");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
              new Claim(JwtRegisteredClaimNames.Sub, tokenRequest.UserId),
              new Claim(ClaimTypes.NameIdentifier, tokenRequest.UserId),
              new Claim("RoleLevel", tokenRequest.RoleLevel.ToString())
            };

            foreach (var permission in tokenRequest.Permissions)
            {
                claims.Add(new Claim("Permission", permission));
            }

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience.First(), // أو نختار حسب السيناريو
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_options.ExpireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];

            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }
    }
}   