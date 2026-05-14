using EF_core.BLL.interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging;

namespace EF_core.Models
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<JwtService> _logger;

        public JwtService(IConfiguration config, ILogger<JwtService> logger)
        {
            _config = config;
            _logger = logger;
        }
        public string GenerateToken(User user)
        {
            try
            {
                _logger.LogInformation($"Generating token for user: {user.UserName}, email: {user.Email}");

                var claims = new[]
                {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)  // חשוב להחזיר את ה-ROLE מה-DB
        };

                // קבלת מפתח מה-config
                var keyString = _config["Jwt:Key"] ?? throw new Exception("JWT Key is missing in configuration.");

                if (Encoding.UTF8.GetBytes(keyString).Length < 32)
                {
                    throw new Exception("JWT Key is too short. Minimum 32 bytes required for HS256.");
                }

                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
                var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

                var expireMinutes = double.Parse(_config["Jwt:ExpireMinutes"] ?? "60");

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(expireMinutes),
                    signingCredentials: creds
                );

                var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
                _logger.LogInformation("JWT token successfully generated.");
                return jwtToken;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating JWT token for user {user.UserName}: {ex}");
                throw;
            }
        }
    }
}

