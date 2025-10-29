using System.Collections.Generic;
using System.Threading.Tasks;
using TestUsers.Models; // ✅ Adjust if your namespace differs

namespace TestUsers.Interface
{
    /// <summary>
    /// Defines asynchronous CRUD operations for TestUser entities.
    /// </summary>
    public interface ITestUserInterface
    {
        /// <summary>
        /// Retrieves all users from the database (including decrypted passwords handled in controller).
        /// </summary>
        Task<IEnumerable<TestUser>> GetAllUsersAsync();

        /// <summary>
        /// Retrieves a specific user by Employee ID.
        /// </summary>
        Task<TestUser?> GetUserByIdAsync(int id);

        /// <summary>
        /// Retrieves a specific user by username.
        /// </summary>
        Task<TestUser?> GetUserByUsernameAsync(string username);

        /// <summary>
        /// Adds a new user to the database (password encrypted before saving).
        /// </summary>
        Task<TestUser> AddUserAsync(TestUser user);

        /// <summary>
        /// Updates an existing user's details (password re-encrypted before saving).
        /// </summary>
        Task UpdateUserAsync(TestUser user);

        /// <summary>
        /// Marks a user as deleted (soft delete).
        /// </summary>
        Task DeleteUserAsync(int id);
    }
}
