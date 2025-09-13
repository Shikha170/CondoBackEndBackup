using CondoClaims.Data;
using CondoClaims.Model.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using CondoClaims.Model.Dto;

namespace CondoClaims.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IConfiguration _configuration;

        // Constructor to inject dependencies
        public AuthService(ApplicationDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        public async Task<String?> LoginAsync(UserDto req)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
            if (user == null)
            {
                return null;
            }
            string role = req.Role.ToString();
            if (role != "User")
            {
                if (!CheckKey(req.Key))
                {
                    return null;
                }
            }
            if (new PasswordHasher<UserModel>().VerifyHashedPassword(user, user.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }
            var token = CreateToken(user);
            return token;
        }


        public async Task<UserModel?> RegisterAsync(UserDto req)
        {
            // Check if the username already exists
            if (req is null)
            {
                return null;
            }
            if (await _dbContext.Users.AnyAsync(u => u.Username == req.Username))
            {
                return null; // Return null if the user already exists
            }

            // Check if the request object is null

            string role = req.Role.ToString();
            if (role != "User" && !CheckKey(req.Key))
            {
                return null;
            }


            // Create a new user instance
            var user = new UserModel();
            user.UserId = Guid.NewGuid(); // Generate a new GUID for the UserId
            user.Username = req.Username;
            user.Email = req.Email;
            user.PasswordHash = new PasswordHasher<UserModel>().HashPassword(user, req.Password); // Hash the password
            user.Role = req.Role;
            user.CreatedDate = DateTime.UtcNow;
            user.IsDeleted = false; // Default to not deleted

            // Add the user to the database
            await _dbContext.Users.AddAsync(user);

            // Save changes to the database
            await _dbContext.SaveChangesAsync();

            // Return the newly created user
            return user;
        }


        private string CreateToken(UserModel user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())
            };

            // Use IConfiguration to get keys from appsettings.json
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:TokenKey")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
                audience: _configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }



        private bool CheckKey(string key)
        {
            // Retrieve the key value from configuration
            var configKey = _configuration.GetValue<string>("AppSettings:Key");

            // Compare the retrieved key with the input key
            return configKey == key;
        }

    }
}

