using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SourceCode.Data;
using SourceCode.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SourceCode.Controllers.JwtAuthenticationServices
{
    public class JwtAuthenticationController : Controller
    {
        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;

        public JwtAuthenticationController(SilverShoreDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // method to generate token
        public string GenerateToken(Users User)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var identity = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.UserData, User.Email),
                new Claim(ClaimTypes.Name, $"{User.FirstName} {User.LastName}"),
              //  new Claim(ClaimTypes.Role, User.Role),
                new Claim("CompanyName", "Neilsoft")
            });

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = identity,
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = credential
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
