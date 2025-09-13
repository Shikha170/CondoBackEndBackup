using CondoClaims.Model;
using System.Security.Claims;
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CondoClaims.Data;
using CondoClaims.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace CondoClaims.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly  ApplicationDbContext  _dbContext;
        public NotificationController(ApplicationDbContext dbcontext)
        {
            _dbContext = dbcontext;
        }


        [HttpGet("GetYouNotification")]
        public async Task<IActionResult> GetUserNotification()
        {
            // Get User ID from claims
            var userIdString = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized("No user ID found in the claims.");
            }

            if (!Guid.TryParse(userIdString, out Guid userId))
            {
                return Unauthorized("Invalid user ID format.");
            }

            // Check if the user exists
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return Unauthorized("User not found.");
            }

            if (user.Role != RoleType.User)
            {
                return Forbid("You do not have permission to access this resource.");
            }

            try
            {
                // Fetch notifications
                var notifications = await _dbContext.Notifications
                    .Where(n => n.UserId == userId)
                    .ToListAsync();

                if (!notifications.Any())
                {
                    return NotFound("No notifications found.");
                }

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error fetching notifications: {ex.Message}");

                // Return a 500 error response
                return StatusCode(500, "An error occurred while fetching notifications.");
            }
        }


        [HttpGet("GetAllNotifications")]
        public async Task<List<Notification>> GetAllNotifications()
        {
            var userIdString = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
            {
                throw new Exception("Unauthorized: No user ID found.");
            }

            if (!Guid.TryParse(userIdString, out Guid userId))
            {
                throw new Exception("Unauthorized: Invalid user ID format.");
            }

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId) ?? throw new Exception("Unauthorized: User not found.");
            if (user.Role != RoleType.Adjuster)
            {
                throw new Exception("wrong method calling ");
            }
            try
            {
                return await _dbContext.Notifications
                    .Where(n => n.ForAdjuster == true) // Direct GUID comparison
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching notifications: {ex.Message}");
            }
        }

        [HttpGet("read/{Id}")]
        public async Task<ActionResult<Notification>> UpdateRead(Guid Id)
        {
            var userIdString = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString))
            {
                throw new Exception("Unauthorized: No user ID found.");
            }

            if (!Guid.TryParse(userIdString, out Guid userId))
            {
                throw new Exception("Unauthorized: Invalid user ID format.");
            }

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId)
                       ?? throw new Exception("Unauthorized: User not found.");

            var notification = await _dbContext.Notifications.FirstOrDefaultAsync(n => n.NotificationId == Id);
            if (notification == null)
            {
                return BadRequest("No notification found.");
            }
            if (user.UserId != notification.UserId)
            {
                return BadRequest("Play with you notifications only");
            }

            notification.IsActive = true;

            _dbContext.Notifications.Update(notification);
            await _dbContext.SaveChangesAsync();

            return Ok(notification);
        }
    }
}
