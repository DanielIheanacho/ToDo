using Microsoft.Extensions.Configuration;
using ToDo.Models.Models;
using ToDo.Service.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ToDo.Service.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;
        
        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"] 
                ?? throw new InvalidOperationException("JWT signing key is not configured");
            var jwtIssuer = _configuration["Jwt:Issuer"] 
                ?? throw new InvalidOperationException("JWT Issuer is not configured");
            var jwtAudience = _configuration["Jwt:Audience"] 
                ?? throw new InvalidOperationException("JWT Audience is not configured");
            var jwtExpirationMinutes = _configuration["Jwt:ExpirationMinutes"] 
                ?? throw new InvalidOperationException("JWT expiration minutes is not configured");

            var keyBytes = Convert.FromBase64String(jwtKey);

            if(keyBytes.Length < 32)
            {
                throw new InvalidOperationException("JWT signing key must be at least 256 bits.");
            }

            var securityKey = new SymmetricSecurityKey(keyBytes);

            var signingCredentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            if (!int.TryParse(jwtExpirationMinutes, out int expirationMinutes)
                || expirationMinutes <= 0)
            {
                throw new InvalidOperationException("Jwt expiration minutes not configured properly.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName, user.FirstName),
                new Claim(ClaimTypes.Surname, user.LastName)
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: signingCredentials
                );

            var tokenHandler = new JwtSecurityTokenHandler();

            return tokenHandler.WriteToken(token);
        }
    }
}
