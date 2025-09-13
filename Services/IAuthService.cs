using CondoClaims.Model.Entity;
using System.Threading.Tasks;
using CondoClaims.Model.Dto;
using CondoClaims.Services;

namespace CondoClaims.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Handles user login and returns a JWT token if successful.
        /// </summary>
        /// <param name="req">The user login request DTO containing username and password.</param>
        /// <returns>A JWT token as a string, or null if login fails.</returns>
        Task<string?> LoginAsync(UserDto req);

        /// <summary>
        /// Registers a new user and saves them to the database.
        /// </summary>
        /// <param name="req">The user registration DTO containing user details.</param>
        /// <returns>The created UserModel object, or null if the username already exists.</returns>
        Task<UserModel?> RegisterAsync(UserDto req);
    }
}
