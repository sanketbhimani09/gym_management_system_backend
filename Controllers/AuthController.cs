using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase    
    {
        #region Configuration
        private readonly IConfiguration _configuration;  // Inject IConfiguration

        private readonly AuthRepository _authRepository;

        public AuthController(IConfiguration configuration, AuthRepository authRepository)
        {
            _configuration = configuration;  // Assign to the field
            _authRepository = authRepository;
        }

        #endregion

        #region LoginMethod

        [HttpPost("admin-login")]
        public IActionResult Login([FromBody] LoginReqModel loginReqModel)
        {
            if (loginReqModel == null)
            {
                return BadRequest(new { Message = "Invalid request payload." });
            }

            var user = _authRepository.ValidateAdmin(loginReqModel.UserName, loginReqModel.Password);

            if (user == null)
            {
                return Unauthorized(new { Message = "Invalid credentials or role." });
            }

            // Generate a JWT token
            var token = GenerateJwtToken(user);

            return Ok(new
            {
                Message = "Login successful",
                User = new { user.SystemUserId, user.FullName, user.Role },
                Token = token
            });
        }


        [HttpPost("user-login")]
        public IActionResult UserLogin([FromBody] LoginReqModel loginReqModel)
        {
            if (loginReqModel == null)
            {
                return BadRequest(new { Message = "Invalid request payload." });
            }
            var user = _authRepository.ValidateMember(loginReqModel.UserName, loginReqModel.Password);

            if (user == null)
            {
                return Unauthorized(new { Message = "Invalid credentials or role." });
            }
                
            // Generate a JWT token
            var token = GenerateJwtTokenForMembers(user);

            return Ok(new
            {
                Message = "Login successful",
                User = new { user.FullName, user.MemberID },
                Token = token
            });
        }

        #endregion

        #region JWT
        private string GenerateJwtToken(SystemUsersModel user)
        {
            var jwtKey = _configuration["JWT:Key"]; // Load from appsettings.json
            var issuer = _configuration["JWT:Issuer"];
            var audience = _configuration["JWT:Audience"];

            // Create symmetric security key
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Add claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.SystemUserId.ToString())
            };

            // Define token properties
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60), // Token expiration
                signingCredentials: credentials
            );

            // Generate and return token
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateJwtTokenForMembers(MembersModel user)
        {
            var jwtKey = _configuration["JWT:Key"]; // Load from appsettings.json
            var issuer = _configuration["JWT:Issuer"];
            var audience = _configuration["JWT:Audience"];

            // Create symmetric security key
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Add claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, "User"),// <-- hardcoded User role
                new Claim("UserId", user.MemberID.ToString())
            };

            // Define token properties
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60), // Token expiration
                signingCredentials: credentials
            );

            // Generate and return token
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        #endregion
    }
}
