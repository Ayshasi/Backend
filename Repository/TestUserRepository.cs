using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TestUsers.Helpers;
using TestUsers.Interface;
using TestUsers.Models;

namespace TestUsers.Repository
{
    public class TestUserRepository : ITestUserInterface
    {
        private readonly KpianalyticsDevContext _context;

        public TestUserRepository(KpianalyticsDevContext context)
        {
            _context = context;
        }

        // ------------------ GET ALL USERS ------------------
        public async Task<IEnumerable<TestUser>> GetAllUsersAsync()
        {
            try
            {
                var users = await _context.TestUsers
                    .Where(u => !u.IsDeleted)
                    .ToListAsync();

                foreach (var user in users)
                {
                    if (!string.IsNullOrEmpty(user.PasswordHash))
                    {
                        try
                        {
                            user.PasswordHash = AesEncryptionHelper.Decrypt(user.PasswordHash);
                        }
                        catch
                        {
                            user.PasswordHash = "Decryption failed";
                        }
                    }
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching users: {ex.Message}", ex);
            }
        }

        // ------------------ GET USER BY USERNAME ------------------
        public async Task<TestUser?> GetUserByUsernameAsync(string username)
        {
            try
            {
                return await _context.TestUsers
                    .FirstOrDefaultAsync(u => u.Username == username && !u.IsDeleted);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching user by username: {ex.Message}", ex);
            }
        }

        // ------------------ GET USER BY ID ------------------
        public async Task<TestUser?> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _context.TestUsers
                    .FirstOrDefaultAsync(u => u.EmpId == id && !u.IsDeleted);

                if (user != null && !string.IsNullOrEmpty(user.PasswordHash))
                {
                    try
                    {
                        user.PasswordHash = AesEncryptionHelper.Decrypt(user.PasswordHash);
                    }
                    catch
                    {
                        user.PasswordHash = "Decryption failed";
                    }
                }

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching user by ID: {ex.Message}", ex);
            }
        }

        // ------------------ ADD USER ------------------
        public async Task<TestUser> AddUserAsync(TestUser user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                    throw new ArgumentException("Password cannot be empty.");

                user.PasswordHash = AesEncryptionHelper.Encrypt(user.PasswordHash);
                user.IsDeleted = false;

                await _context.TestUsers.AddAsync(user);
                await _context.SaveChangesAsync();

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding user: {ex.Message}", ex);
            }
        }

        // ------------------ UPDATE USER ------------------
        public async Task UpdateUserAsync(TestUser user)
        {
            try
            {
                var existingUser = await _context.TestUsers
                    .FirstOrDefaultAsync(u => u.EmpId == user.EmpId);

                if (existingUser == null)
                    throw new KeyNotFoundException("User not found.");

                existingUser.Username = user.Username;

                if (!string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    existingUser.PasswordHash = AesEncryptionHelper.Encrypt(user.PasswordHash);
                }

                existingUser.IsDeleted = user.IsDeleted;

                _context.TestUsers.Update(existingUser);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating user: {ex.Message}", ex);
            }
        }

        // ------------------ DELETE (SOFT DELETE) ------------------
        public async Task DeleteUserAsync(int id)
        {
            try
            {
                var user = await _context.TestUsers.FindAsync(id);
                if (user == null)
                    throw new KeyNotFoundException("User not found.");

                user.IsDeleted = true;
                _context.TestUsers.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting user: {ex.Message}", ex);
            }
        }
    }
}
