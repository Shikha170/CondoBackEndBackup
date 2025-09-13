using System.Security.Claims;
using CondoClaims.Data;
using CondoClaims.Model.Dto;
using CondoClaims.Model.Entity;
using CondoClaims.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoClaims.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase // Removed the `()` after the class name
    {
        // Static user instance for demonstration purposes
        public static UserModel user = new();
        private readonly ApplicationDbContext _dbContext;

        // Injected IConfiguration instance
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        // Constructor with IConfiguration dependency injection
        public UserController(IConfiguration configuration, IAuthService authService ,ApplicationDbContext dbContext)
        {
            _configuration = configuration;
            _authService = authService;
            _dbContext = dbContext;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserModel>> Register(UserDto request)
        {
            if (request is null)
            {
                return BadRequest("Invalid request payload.");
            }
            var user = await _authService.RegisterAsync(request);
            if (user == null)
            {
                return BadRequest("User already Exists");
            }
            return Ok(user);

            // Create a new UserModel instance

        }

        [HttpPost("login")]
        public async Task<ActionResult<UserModel>> Login(UserDto req)
        {
            if (req is null)
            {
                return BadRequest();
            }

            var token = await _authService.LoginAsync(req);

            if (token == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            // Set the token in cookies
            HttpContext.Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true, // Prevents client-side scripts from accessing the cookie
                Secure = true,   // Ensures the cookie is only sent over HTTPS
                SameSite = SameSiteMode.Strict, // Prevents cross-site requests from sending the cookie
                Expires = DateTime.UtcNow.AddDays(1) // Sets an expiration for the cookie
            });

            return Ok("Login successful and token set in cookies.");
        }

        [Authorize]
        [HttpGet("logout")]
        public IActionResult Logout()
        {
            // Remove the AuthToken cookie by setting its expiration date to the past

            HttpContext.Response.Cookies.Append("AuthToken", "", new CookieOptions
            {
                HttpOnly = true, // Keep the cookie secure
                Secure = true,   // Ensure it is only sent over HTTPS
                SameSite = SameSiteMode.Strict, // Prevent cross-site requests
                Expires = DateTime.UtcNow.AddDays(-1) // Expire the cookie immediately
            });

            return Ok("Logged out successfully.");
        }
        [Authorize]
        [HttpGet("GetClaims")]
        public async Task<List<CreateClaimResponseDto>> GetUserClaimsAsync()
        {
            // Validate userId
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null)
            {
                throw new ArgumentException("UserId cannot be null or empty.", nameof(userId));
            }
           
            // Ensure the user exists and is not deleted
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.UserId.ToString() == userId && !u.IsDeleted);

            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found or has been marked as deleted.");
            }

            // Fetch claims for the logged-in user where the policy is not deleted
            var claims = await (from fnol in _dbContext.CondoFNOLs
                                join policy in _dbContext.PolicyDetails
                                on fnol.PolicyId equals policy.PolicyId
                                where fnol.UserId.ToString() == userId && !fnol.IsDeleted && fnol.IsSelected
                                select new CreateClaimResponseDto
                                {
                                    ClaimId = fnol.ClaimId,
                                    UserId = fnol.UserId,
                                    InsuredName = fnol.InsuredName,
                                    Email = fnol.Email,
                                    ContactNumber = fnol.ContactNumber,
                                    ApartmentUnit = fnol.ApartmentUnit,
                                    FilingDate = fnol.FilingDate,
                                    LossDescription = fnol.LossDescription,
                                    LossLocationAddress = fnol.LossLocationAddress,
                                    WitnessName = fnol.WitnessName,
                                    WitnessContact = fnol.WitnessContact,
                                    WitnessAddress = fnol.WitnessAddress,
                                    UserClaimAmount = fnol.UserClaimAmount,
                                    ClaimAmount = fnol.ClaimAmount,
                                    ClaimStatus = fnol.ClaimStatus,
                                    IsAdditionalLivingExpenseTaken = fnol.IsAdditionalLivingExpenseTaken,
                                    IsPersonalBelongingsOrStructuralDamageTaken = fnol.IsPersonalBelongingsOrStructuralDamageTaken,
                                    IsPersonalLiabilityTaken = fnol.IsPersonalLiabilityTaken,
                                    IsSelected = fnol.IsSelected,
                                    PolicyId=fnol.PolicyId,
                                    CoverageLimit = policy.CoverageLimit,
                                    ExpirationDate = policy.ExpirationDate,
                                    Deductible = policy.Deductible,
                                    ExpenseReserve = policy.ExpenseReserve,
                                    IsTemporaryHousingCovered = fnol.IsTemporaryHousingCovered,
                                    IsMealsCovered = fnol.IsMealsCovered,
                                    IsTransportationCovered = fnol.IsTransportationCovered,
                                    IsWallsCovered = fnol.IsWallsCovered,
                                    IsRoofCovered = fnol.IsRoofCovered,
                                    IsElectronicsCovered = fnol.IsElectronicsCovered,
                                    IsFurnitureCovered = fnol.IsFurnitureCovered,
                                    IsBodilyInjuryCovered = fnol.IsBodilyInjuryCovered,
                                    IsPropertyDamageToOthersCovered = fnol.IsBodilyInjuryCovered,
                                    IsLegalDefenseCostsCovered = fnol.IsLegalDefenseCostsCovered,
                                    DamageExpense = fnol.DamageExpense,
                                    LossExpense = fnol.LossExpense,
                                    LiabilityExpense = fnol.LiabilityExpense,
                                    LeftDamageExpense = policy.DamageExpense,
                                    LeftLossExpense = policy.LossExpense,
                                    LeftLiabilityExpense = policy.LiabilityExpense,

                                })
                    .ToListAsync();


            // Return the claims as a response DTO
            return claims;
        }

        [Authorize]
        [HttpGet("getCurrent")]
        public async Task<ActionResult<UserModel>> GetCurrentUser()
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null)
            {
                return Ok("unauthorised");
            }

            // Ensure the user exists and is not deleted
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.UserId.ToString() == userId && !u.IsDeleted);

            if (user == null)
            {
                return Unauthorized("please login first");
            }
            return Ok(user);

        }

    }
}
