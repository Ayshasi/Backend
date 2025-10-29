using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TestUsers.Helpers;
using TestUsers.Interface;
using TestUsers.Models;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ITestUserInterface _repository;
    private readonly IConfiguration _config;

    public AuthController(ITestUserInterface repository, IConfiguration config)
    {
        _repository = repository;
        _config = config;
    }
    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] TestUser loginRequest)
    {
        try
        {
            if (loginRequest == null ||
                string.IsNullOrWhiteSpace(loginRequest.Username) ||
                string.IsNullOrWhiteSpace(loginRequest.PasswordHash))
            {
                return BadRequest(new { Message = "Invalid login request" });
            }

            var user = await _repository.GetUserByUsernameAsync(loginRequest.Username);

            if (user == null || user.IsDeleted)
            {
                return Unauthorized(new { Message = "User not found or deleted" });
            }

            bool passwordMatches = false;

            // 🔹 Case 1: Compare with decrypted DB password (plain input)
            try
            {
                string decryptedPassword = AesEncryptionHelper.Decrypt(user.PasswordHash);
                if (decryptedPassword == loginRequest.PasswordHash)
                    passwordMatches = true;
            }
            catch
            {
                // ignore, not a valid plain password
            }

            // 🔹 Case 2: Compare with encrypted password directly
            if (!passwordMatches && user.PasswordHash == loginRequest.PasswordHash)
                passwordMatches = true;

            if (!passwordMatches)
                return Unauthorized(new { Message = "Invalid username or password" });

            // ✅ Generate JWT token
            string token = GenerateJwtToken(user);

            return Ok(new
            {
                Message = "Login successful",
                Username = user.Username,
                Token = token
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Login failed", Error = ex.Message });
        }
    }


    private string GenerateJwtToken(TestUser user)
    {
        var jwtKey = _config["Jwt:Key"];
        var jwtIssuer = _config["Jwt:Issuer"];
        var jwtAudience = _config["Jwt:Audience"];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("EmpId", user.EmpId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
