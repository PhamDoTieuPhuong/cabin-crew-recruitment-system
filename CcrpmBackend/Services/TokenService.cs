using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CcrpmBackend.Models;

namespace CcrpmBackend.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string CreateToken(User user, List<string> roles)
        {
            // 1. Lấy SecretKey và kiểm tra Null
            var secretKey = _config["JwtSettings:SecretKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("JwtSettings:SecretKey chưa được cấu hình trong appsettings.json");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            // Thêm các vai trò (Role) vào Claims
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            // 2. Tạo Key an toàn
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
            
            // Lấy thời gian hết hạn (Mặc định 60 phút nếu không cấu hình)
            var tokenLifetimeMinutes = 60.0;
            var lifetimeString = _config["JwtSettings:TokenLifetimeInMinutes"];
            if (!string.IsNullOrEmpty(lifetimeString) && double.TryParse(lifetimeString, out double parsedValue))
            {
                tokenLifetimeMinutes = parsedValue;
            }
            
            var expiration = DateTime.UtcNow.AddMinutes(tokenLifetimeMinutes);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiration,
                SigningCredentials = creds,
                Issuer = _config["JwtSettings:Issuer"],
                Audience = _config["JwtSettings:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}