using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TechMoveGLMS.Shared.Models;

namespace TechMoveGLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // POST /api/auth/login
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var validUsername = _config["Auth:Username"] ?? "admin";
            var validPassword = _config["Auth:Password"] ?? "TechMove2025!";

            if (dto.Username != validUsername || dto.Password != validPassword)
                return Unauthorized(new { message = "Invalid username or password." });

            var token = GenerateJwtToken(dto.Username);
            return Ok(new AuthResponseDto
            {
                Token = token,
                Username = dto.Username,
                Expiry = DateTime.UtcNow.AddHours(8)
            });
        }

        private string GenerateJwtToken(string username)
        {
            var jwtKey = _config["Jwt:Key"] ?? "TechMoveGLMS_SuperSecretKey_2025!!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "User"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "TechMoveGLMS.API",
                audience: _config["Jwt:Audience"] ?? "TechMoveGLMS.Web",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
