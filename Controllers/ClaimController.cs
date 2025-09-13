using System.Net;
using System.Security.Claims;
using CondoClaims.Data;
using CondoClaims.Model;
using CondoClaims.Model.Dto;
using CondoClaims.Model.Entity;
using CondoClaims.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoClaims.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimController : ControllerBase
    {
        private readonly IClaimService _claimService;
        private readonly ApplicationDbContext _context;
        public ClaimController(IClaimService claimService, ApplicationDbContext context)
        {
            _claimService = claimService;
            _context = context;
        }
        [Authorize]
        [HttpGet("ValidatePolicy/{policyId}")]
        public async Task<IActionResult> ValidatePolicy(Guid policyId)
        {
            // Find the policy by its ID
            var policy = await _context.PolicyDetails.FindAsync(policyId);
            if (policy == null)
            {
                return NotFound(new { isValid = false, message = "Policy not found." });
            }

            // Check if the policy is expired
            if (policy.ExpirationDate < DateTime.UtcNow)
            {
                return BadRequest(new { isValid = false, message = "Policy is expired." });
            }

            // If the policy exists and is not expired
            return Ok(new { isValid = true, message = "Policy is valid and active." });
        }


        [Authorize]
        [HttpPost("CreateClaim")]
        public async Task<ActionResult<CreateClaimResponseDto>> CreateClaim([FromBody] CreateClaimRequestDto req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid request data.");
                }
                if (req == null)
                {
                    return BadRequest();
                }
                var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User ID could not be retrieved. Please log in.");
                }


                //Validate the user

                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId.ToString() == userId);

                if (user is null)
                {
                    return Unauthorized("please login first");
                }
                if (user?.Role != RoleType.User)
                {
                    return BadRequest("You are not authorized to create a claim.");
                }
                var coverageAmount = await _claimService.CalculateCoverageAndCreateFNOLAsync(req , user.UserId);
                return Ok(new { Message = "Claim created successfully.", CoverageAmount = coverageAmount });
            }
            catch (InvalidOperationException ex)

            {
                Console.WriteLine("this is check1");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("AdjusterUpdate")]
        public async Task<ActionResult<CreateClaimResponseDto>> UpdateStatus([FromBody] UpdateDto req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid request data.");
            }
            try
            {
                // Find the claim by its ClaimId

                var claim = await _context.CondoFNOLs
                  //.Include(q => q.InsuredName) 
                  .FirstOrDefaultAsync(q => q.ClaimId == req.ClaimId && !q.IsDeleted);
                // Include related travelers

                if (claim == null)
                {
                    Console.WriteLine(claim + "not satyam");
                    return NotFound("Claim not found.");
                }

                // Step 2: Retrieve the associated policy using PolicyId
                var policy = await _context.PolicyDetails
                    .FirstOrDefaultAsync(p => p.PolicyId == claim.PolicyId);

                if (policy == null)
                {
                    return NotFound("Associated policy not found.");
                }

                // Update the status and coverage amount
                claim.ClaimStatus = req.ClaimStatus;
                claim.ClaimAmount = req.ClaimAmount;



                // Step 4: Update CoverageLimit, Deductible, and Reassign Percentages
                policy.CoverageLimit -= req.ClaimAmount;
                policy.CoverageLimit = Math.Max(policy.CoverageLimit, 0);

                if (policy.Deductible > 0)
                {
                    policy.Deductible = 0; // Deductible applied once
                }

                // Reassign percentages based on the updated CoverageLimit
                policy.LossExpense = policy.CoverageLimit * 0.4m; // 40% of updated CoverageLimit
                policy.DamageExpense = policy.CoverageLimit * 0.4m; // 40% of updated CoverageLimit
                policy.LiabilityExpense = policy.CoverageLimit * 0.2m; // 20% of updated CoverageLimit
                //var notification = new Notification
                //{
                //    NotificationId = Guid.NewGuid(),
                //    NotificationName = "Quote Reviewed",
                //    Description = req.Description,
                //    ForUnderwriter = false,
                //    QuoteId = quote.QuoteId,
                //    UserId = quote.UserId,
                //    Created = DateTime.Now,
                //    IsActive = true
                //};

                _context.PolicyDetails.Update(policy);
                // Save changes to the database
                _context.CondoFNOLs.Update(claim);
                await _context.SaveChangesAsync();

                // Prepare and return the response
                var response = new CreateClaimResponseDto
                {
                    //ClaimId = claim.ClaimId,
                    //InsuredName = claim.InsuredName,
                    //Email = claim.Email,
                    //ContactNumber = claim.ContactNumber,

                    //ApartmentUnit = claim.ApartmentUnit,
                    //FilingDate = claim.FilingDate,
                    ////CoverageLimit = claim.CoverageLimit,
                    //LossLocationAddress = claim.LossLocationAddress,
                    //UserClaimAmount = claim.UserClaimAmount,
                    //ClaimAmount = claim.ClaimAmount,
                    //ClaimStatus = claim.ClaimStatus,
                    //IsAdditionalLivingExpenseTaken = claim.IsAdditionalLivingExpenseTaken,
                    //IsPersonalBelongingsOrStructuralDamageTaken = claim.IsPersonalBelongingsOrStructuralDamageTaken,
                    //IsPersonalLiabilityTaken = claim.IsPersonalLiabilityTaken,
                    //PolicyId = claim.PolicyId,
                    //IsSelected = claim.IsSelected,
                    //IsTemporaryHousingCovered=claim.IsTemporaryHousingCovered,
                    //IsMealsCovered=claim.IsMealsCovered,
                    //IsTransportationCovered=claim.IsTransportationCovered,
                    //IsWallsCovered=claim.IsWallsCovered,
                    //IsRoofCovered=claim.IsRoofCovered,
                    //IsElectronicsCovered=claim.IsElectronicsCovered,
                    //IsFurnitureCovered=claim.IsFurnitureCovered,
                    //IsBodilyInjuryCovered=claim.IsBodilyInjuryCovered,
                    //IsPropertyDamageToOthersCovered=claim.IsBodilyInjuryCovered,
                    //IsLegalDefenseCostsCovered=claim.IsLegalDefenseCostsCovered
                    ClaimId = claim.ClaimId,
                    InsuredName = claim.InsuredName,
                    Email = claim.Email,
                    ContactNumber = claim.ContactNumber,
                    ApartmentUnit = claim.ApartmentUnit,
                    FilingDate = claim.FilingDate,
                    LossLocationAddress = claim.LossLocationAddress,
                    UserClaimAmount = claim.UserClaimAmount,
                    ClaimAmount = claim.ClaimAmount,
                    ClaimStatus = claim.ClaimStatus,
                    IsAdditionalLivingExpenseTaken = claim.IsAdditionalLivingExpenseTaken,
                    IsPersonalBelongingsOrStructuralDamageTaken = claim.IsPersonalBelongingsOrStructuralDamageTaken,
                    IsPersonalLiabilityTaken = claim.IsPersonalLiabilityTaken,
                    PolicyId = claim.PolicyId,
                    CoverageLimit = policy.CoverageLimit,
                    LossExpense = policy.LossExpense,
                    DamageExpense = policy.DamageExpense,
                    LiabilityExpense = policy.LiabilityExpense,
                    Deductible = policy.Deductible,
                    IsTemporaryHousingCovered = claim.IsTemporaryHousingCovered,
                    IsMealsCovered = claim.IsMealsCovered,
                    IsTransportationCovered = claim.IsTransportationCovered,
                    IsWallsCovered = claim.IsWallsCovered,
                    IsRoofCovered = claim.IsRoofCovered,
                    IsElectronicsCovered = claim.IsElectronicsCovered,
                    IsFurnitureCovered = claim.IsFurnitureCovered,
                    IsBodilyInjuryCovered = claim.IsBodilyInjuryCovered,
                    IsPropertyDamageToOthersCovered = claim.IsPropertyDamageToOthersCovered,
                    IsLegalDefenseCostsCovered = claim.IsLegalDefenseCostsCovered
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal error: {ex.Message}");
            }
        }


        [Authorize]
        [HttpGet("deleteClaim/{Id}")]
        public async Task<ActionResult<string>> DeleteClaim(Guid Id)
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId.ToString() == userId);
            if (user.Role.ToString() != "User")
            {
                return Unauthorized("please login as Adjuster first");
            }
            var quote = await _context.CondoFNOLs.FirstOrDefaultAsync(q => q.ClaimId == Id && !q.IsDeleted);
            if (quote == null)
            {
                return NotFound("Claim Not found");
            }
            if (quote.UserId != user.UserId)
            {
                return Unauthorized("bhaiya please apna claim delete karen");
            }
            quote.IsDeleted = true;
            _context.Update(quote);
            await _context.SaveChangesAsync();
            return "Claim deleted Succesfully";

        }


        [Authorize]
        [HttpGet("getByClaimId/{Id}")]
        public async Task<ActionResult<CreateClaimResponseDto>> GetByClaimId(Guid Id)
        {
            ///it will only show when isselected will be false
            var newClaim = await _context.CondoFNOLs.FirstOrDefaultAsync(u => u.ClaimId == Id && u.IsSelected);
            var policy = await _context.PolicyDetails.FindAsync(newClaim.PolicyId);
            if (newClaim is null)
            {
                return BadRequest("No claim found by this ID");
            }
            var res = new CreateClaimResponseDto
            {
                ClaimId = newClaim.ClaimId,
                InsuredName = newClaim.InsuredName,
                Email = newClaim.Email,
                ContactNumber = newClaim.ContactNumber,
                LossDescription = newClaim.LossDescription,
                ApartmentUnit = newClaim.ApartmentUnit,
                FilingDate = newClaim.FilingDate,
                UploadPhotos = newClaim.UploadPhotos,
                UploadDocuments = newClaim.UploadDocuments,
                LossLocationAddress = newClaim.LossLocationAddress,
                WitnessName = newClaim.WitnessName,
                WitnessContact = newClaim.WitnessContact,
                WitnessAddress = newClaim.WitnessAddress,
                UserClaimAmount = newClaim.UserClaimAmount,
                ClaimAmount = newClaim.ClaimAmount,
                ClaimStatus = newClaim.ClaimStatus,
                IsAdditionalLivingExpenseTaken = newClaim.IsAdditionalLivingExpenseTaken,
                IsPersonalBelongingsOrStructuralDamageTaken = newClaim.IsPersonalBelongingsOrStructuralDamageTaken,
                IsPersonalLiabilityTaken = newClaim.IsPersonalLiabilityTaken,
                PolicyId = newClaim.PolicyId,
                IsTemporaryHousingCovered = newClaim.IsTemporaryHousingCovered,
                IsMealsCovered = newClaim.IsMealsCovered,
                IsTransportationCovered = newClaim.IsTransportationCovered,
                IsWallsCovered = newClaim.IsWallsCovered,
                IsRoofCovered = newClaim.IsRoofCovered,
                IsElectronicsCovered = newClaim.IsElectronicsCovered,
                IsFurnitureCovered = newClaim.IsFurnitureCovered,
                IsBodilyInjuryCovered = newClaim.IsBodilyInjuryCovered,
                IsPropertyDamageToOthersCovered = newClaim.IsPropertyDamageToOthersCovered,
                IsLegalDefenseCostsCovered = newClaim.IsLegalDefenseCostsCovered,
                Deductible = policy.Deductible,
                ExpenseReserve = policy.ExpenseReserve,
                CoverageLimit = policy.CoverageLimit,
                IsSelected = newClaim.IsSelected,
                DamageExpense = newClaim.DamageExpense,
                LossExpense = newClaim.LossExpense,
                LiabilityExpense = newClaim.LiabilityExpense,
                LeftDamageExpense = policy.DamageExpense,
                LeftLossExpense = policy.LossExpense,
                LeftLiabilityExpense = policy.LiabilityExpense,

            };

            return Ok(res);
        }


        [Authorize]
        [HttpGet("getAllclaims")]
        public async Task<List<CreateClaimResponseDto>> GetAllClaims()
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId.ToString() == userId);
            if (user is null)
            {
                return null;
            }
            if (user.Role.ToString() != "Adjuster")
            {
                return null;
            }
        
            var newClaims = await _context.CondoFNOLs.Where(c => !c.IsDeleted && c.IsSelected).ToListAsync();
            if (newClaims is null)
            {
                return null;
            }
            var res = newClaims.Select(newClaim => new CreateClaimResponseDto
            {
                ClaimId = newClaim.ClaimId,
                InsuredName = newClaim.InsuredName,
                Email = newClaim.Email,
                ContactNumber = newClaim.ContactNumber,
                LossDescription = newClaim.LossDescription,
                ApartmentUnit = newClaim.ApartmentUnit,
                FilingDate = newClaim.FilingDate,
                UploadPhotos = newClaim.UploadPhotos,
                UploadDocuments = newClaim.UploadDocuments,
                LossLocationAddress = newClaim.LossLocationAddress,
                WitnessName = newClaim.WitnessName,
                WitnessContact = newClaim.WitnessContact,
                WitnessAddress = newClaim.WitnessAddress,
                UserClaimAmount = newClaim.UserClaimAmount,
                ClaimAmount = newClaim.ClaimAmount,
                ClaimStatus = newClaim.ClaimStatus,
                IsAdditionalLivingExpenseTaken = newClaim.IsAdditionalLivingExpenseTaken,
                IsPersonalBelongingsOrStructuralDamageTaken = newClaim.IsPersonalBelongingsOrStructuralDamageTaken,
                IsPersonalLiabilityTaken = newClaim.IsPersonalLiabilityTaken,
                PolicyId = newClaim.PolicyId,
                IsTemporaryHousingCovered = newClaim.IsTemporaryHousingCovered,
                IsMealsCovered = newClaim.IsMealsCovered,
                IsTransportationCovered = newClaim.IsTransportationCovered,
                IsWallsCovered = newClaim.IsWallsCovered,
                IsRoofCovered = newClaim.IsRoofCovered,
                IsElectronicsCovered = newClaim.IsElectronicsCovered,
                IsFurnitureCovered = newClaim.IsFurnitureCovered,
                IsBodilyInjuryCovered = newClaim.IsBodilyInjuryCovered,
                IsPropertyDamageToOthersCovered = newClaim.IsPropertyDamageToOthersCovered,
                IsLegalDefenseCostsCovered = newClaim.IsLegalDefenseCostsCovered,
                //Deductible = policy.Deductible,
                //ExpenseReserve = policy.ExpenseReserve,
                //CoverageLimit = policy.CoverageLimit,
                IsSelected = newClaim.IsSelected,


            }).ToList();

            return res;
        }


        [Authorize]
        [HttpGet("selectPlan/{Id}")]
        public async Task<ActionResult<CreateClaimResponseDto>> SelectPlan(Guid Id)
        {
            var newClaim = await _context.CondoFNOLs.FirstOrDefaultAsync(c => c.ClaimId == Id);
            var policy = await _context.PolicyDetails.FindAsync(newClaim.PolicyId);

            if (newClaim == null)
            {
                return NotFound(new { Message = $"Claim with Id {Id} not found" });
            }
            if (Id == Guid.Empty)
            {
                return BadRequest("Invalid Id format.");
            }
            var notification = new Notification
            {
                NotificationId = Guid.NewGuid(),
                NotificationName = "New claim for review",
                UserId = newClaim.UserId,
                ClaimId = newClaim.ClaimId,
                IsActive = true,
                ForAdjuster = true,
                Created = DateTime.Now,
                Description = "Please review it as soon as possible"
            };

            // Add the new claim to the database
            await _context.Notifications.AddAsync(notification);

            newClaim.IsSelected = true;
            await _context.SaveChangesAsync();


            var res = new CreateClaimResponseDto
            {
                ClaimId = newClaim.ClaimId,
                InsuredName = newClaim.InsuredName,
                Email = newClaim.Email,
                ContactNumber = newClaim.ContactNumber,
                LossDescription = newClaim.LossDescription,
                ApartmentUnit = newClaim.ApartmentUnit,
                FilingDate = newClaim.FilingDate,
                UploadPhotos = newClaim.UploadPhotos,
                UploadDocuments = newClaim.UploadDocuments,
                LossLocationAddress = newClaim.LossLocationAddress,
                WitnessName = newClaim.WitnessName,
                WitnessContact = newClaim.WitnessContact,
                WitnessAddress = newClaim.WitnessAddress,
                UserClaimAmount = newClaim.UserClaimAmount,
                ClaimAmount = newClaim.ClaimAmount,
                ClaimStatus = newClaim.ClaimStatus,
                IsAdditionalLivingExpenseTaken = newClaim.IsAdditionalLivingExpenseTaken,
                IsPersonalBelongingsOrStructuralDamageTaken = newClaim.IsPersonalBelongingsOrStructuralDamageTaken,
                IsPersonalLiabilityTaken = newClaim.IsPersonalLiabilityTaken,
                PolicyId = newClaim.PolicyId,
                IsTemporaryHousingCovered = newClaim.IsTemporaryHousingCovered,
                IsMealsCovered = newClaim.IsMealsCovered,
                IsTransportationCovered = newClaim.IsTransportationCovered,
                IsWallsCovered = newClaim.IsWallsCovered,
                IsRoofCovered = newClaim.IsRoofCovered,
                IsElectronicsCovered = newClaim.IsElectronicsCovered,
                IsFurnitureCovered = newClaim.IsFurnitureCovered,
                IsBodilyInjuryCovered = newClaim.IsBodilyInjuryCovered,
                IsPropertyDamageToOthersCovered = newClaim.IsPropertyDamageToOthersCovered,
                IsLegalDefenseCostsCovered = newClaim.IsLegalDefenseCostsCovered,
                Deductible = policy.Deductible,
                ExpenseReserve = policy.ExpenseReserve,
                CoverageLimit = policy.CoverageLimit,
                IsSelected = newClaim.IsSelected,
                DamageExpense = newClaim.DamageExpense,
                LossExpense = newClaim.LossExpense,
                LiabilityExpense = newClaim.LiabilityExpense,

            };

            return Ok(res);
        }

    }
}
