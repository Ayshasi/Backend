using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using TestUsers.Interface;
using TestUsers.Models;
using TestUsers.Helpers; // 🔐 AES Helper

namespace TestUsers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")] // ✅ Enforce JWT Bearer Authorization
    public class TestUserController : ControllerBase
    {
        private readonly ITestUserInterface _repository;

        public TestUserController(ITestUserInterface repository)
        {
            _repository = repository;
        }

        // ✅ GET ALL USERS (Decrypted Passwords)
        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            try
            {
                var users = await _repository.GetAllUsersAsync();

                var userList = users.Select(u => new
                {
                    u.EmpId,
                    u.Username,
                    Password = SafeDecrypt(u.PasswordHash),
                    u.IsDeleted
                });

                return Ok(userList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to retrieve users", Error = ex.Message });
            }
        }

        // ✅ GET USER BY ID (Decrypted Password)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var user = await _repository.GetUserByIdAsync(id);
                if (user == null)
                    return NotFound(new { Message = "User not found" });

                string decryptedPassword = SafeDecrypt(user.PasswordHash);

                return Ok(new
                {
                    user.EmpId,
                    user.Username,
                    DecryptedPassword = decryptedPassword,
                    user.IsDeleted
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to retrieve user", Error = ex.Message });
            }
        }

        // 👥 SIGNUP (Allowed without token)
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] TestUser user)
        {
            try
            {
                if (user == null || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.PasswordHash))
                    return BadRequest("Username and password are required");

                user.PasswordHash = AesEncryptionHelper.Encrypt(user.PasswordHash); // 🔐 Encrypt before saving

                var addedUser = await _repository.AddUserAsync(user);
                return CreatedAtAction(nameof(GetUser), new { id = addedUser.EmpId }, new
                {
                    addedUser.EmpId,
                    addedUser.Username,
                    Message = "User created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to create user", Error = ex.Message });
            }
        }

        // ✏️ UPDATE USER (Encrypt password again)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] TestUser user)
        {
            try
            {
                if (id != user.EmpId)
                    return BadRequest(new { Message = "User ID mismatch" });

                user.PasswordHash = AesEncryptionHelper.Encrypt(user.PasswordHash); // 🔐 Re-encrypt password

                await _repository.UpdateUserAsync(user);
                return Ok(new { Message = "User updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to update user", Error = ex.Message });
            }
        }

        // ❌ SOFT DELETE USER (IsDeleted = true)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                await _repository.DeleteUserAsync(id);
                return Ok(new { Message = "User marked as deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to delete user", Error = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet("DecryptPassword")]
        public async Task<IActionResult> DecryptPassword([FromQuery] string username)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                    return BadRequest(new { Message = "Username is required" });

                var user = await _repository.GetUserByUsernameAsync(username);
                if (user == null)
                    return NotFound(new { Message = "User not found" });

                string decryptedPassword = AesEncryptionHelper.Decrypt(user.PasswordHash);

                return Ok(new
                {
                    Username = user.Username,
                    DecryptedPassword = decryptedPassword
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Decryption failed", Error = ex.Message });
            }
        }


        // 🛡️ Safe Decrypt helper (Avoid crash if invalid data)
        private string SafeDecrypt(string cipherText)
        {
            try
            {
                return AesEncryptionHelper.Decrypt(cipherText);
            }
            catch
            {
                return "Decryption failed";
            }
        }
    }
}
