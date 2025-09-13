using System.Security.Claims;
using CondoClaims.Data;
using CondoClaims.Model;
using CondoClaims.Model.Dto;
using CondoClaims.Model.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoClaims.Services
{
    public class ClaimService : IClaimService
    {
        private readonly ApplicationDbContext _context;

        public ClaimService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CreateClaimResponseDto> CalculateCoverageAndCreateFNOLAsync(CreateClaimRequestDto req , Guid UserId)
        {    

            if (req == null)
            {
                throw new ArgumentNullException(nameof(req), "Invalid claim request.");
            }

            // Step 1: Calculate Coverage Amount
          



            //Step 2: Validate Claim Against Policy
            var policy = await _context.PolicyDetails.FindAsync(req.PolicyId);
            // Check for invalid or expired policy, but allow new policies to be added

            if (policy == null)
            {
                throw new ArgumentNullException(nameof(req), "No policy found");
            }
            decimal coverageAmount = CalculateCoverage(req, policy);

            // Create a new claim
            var newClaim = new CondoFNOLModel
            {
                ClaimId = Guid.NewGuid(),
                InsuredName = req.InsuredName,
                Email = req.Email,
                ContactNumber = req.ContactNumber,
                LossDescription = req.LossDescription,
                ApartmentUnit = req.ApartmentUnit,
                FilingDate = req.FilingDate,
                UploadPhotos = req.UploadPhotos,
                UploadDocuments = req.UploadDocuments,
                LossLocationAddress = req.LossLocationAddress,
                WitnessName = req.WitnessName,
                WitnessContact = req.WitnessContact,
                WitnessAddress = req.WitnessAddress,
                UserClaimAmount = req.UserClaimAmount,
                IsDeleted = false,
                IsSelected = false,
                ClaimAmount = coverageAmount,
                IsAdditionalLivingExpenseTaken = req.IsAdditionalLivingExpenseTaken,
                ClaimStatus = StatusEnum.Pending,
                IsPersonalBelongingsOrStructuralDamageTaken = req.IsPersonalBelongingsOrStructuralDamageTaken,
                IsPersonalLiabilityTaken = req.IsPersonalLiabilityTaken,
                IsTemporaryHousingCovered = req.IsTemporaryHousingCovered,
                IsMealsCovered = req.IsMealsCovered,
                IsTransportationCovered = req.IsTransportationCovered,
                IsWallsCovered = req.IsWallsCovered,
                IsRoofCovered = req.IsRoofCovered,
                IsElectronicsCovered = req.IsElectronicsCovered,
                IsFurnitureCovered = req.IsFurnitureCovered,
                IsBodilyInjuryCovered = req.IsBodilyInjuryCovered,
                IsPropertyDamageToOthersCovered = req.IsBodilyInjuryCovered,
                IsLegalDefenseCostsCovered = req.IsLegalDefenseCostsCovered,
                UserId = UserId,
                PolicyId = req.PolicyId,
                DamageExpense=req.DamageExpense,
                LossExpense=req.LossExpense,
                LiabilityExpense=req.LiabilityExpense

            };
            
            await _context.CondoFNOLs.AddAsync(newClaim);
            await _context.SaveChangesAsync();

            // Map to response DTO
            return new CreateClaimResponseDto
            {
                ClaimId = newClaim.ClaimId,
                InsuredName = newClaim.InsuredName,
                Email = newClaim.Email,
                ContactNumber = newClaim.ContactNumber,
                ApartmentUnit = newClaim.ApartmentUnit,
                FilingDate = newClaim.FilingDate,
                LossDescription = newClaim.LossDescription,
                LossLocationAddress = newClaim.LossLocationAddress,
                UserClaimAmount = newClaim.UserClaimAmount,
                ClaimAmount = newClaim.ClaimAmount,
                ClaimStatus = newClaim.ClaimStatus,
                IsAdditionalLivingExpenseTaken = newClaim.IsAdditionalLivingExpenseTaken,
                IsPersonalBelongingsOrStructuralDamageTaken = newClaim.IsPersonalBelongingsOrStructuralDamageTaken,
                IsPersonalLiabilityTaken = newClaim.IsPersonalLiabilityTaken,
                PolicyId = newClaim.PolicyId,
                CoverageLimit = policy.CoverageLimit, // Fetch from PolicyDetailsModel
                ExpirationDate = policy.ExpirationDate, // Fetch from PolicyDetailsModel
                Deductible = policy.Deductible, // Fetch from PolicyDetailsModel
                ExpenseReserve=policy.ExpenseReserve,
                IsTemporaryHousingCovered = newClaim.IsTemporaryHousingCovered,
                IsMealsCovered = newClaim.IsMealsCovered,
                IsTransportationCovered = newClaim.IsTransportationCovered,
                IsWallsCovered = newClaim.IsWallsCovered,
                IsRoofCovered = newClaim.IsRoofCovered,
                IsElectronicsCovered = newClaim.IsElectronicsCovered,
                IsFurnitureCovered = newClaim.IsFurnitureCovered,
                IsBodilyInjuryCovered = newClaim.IsBodilyInjuryCovered,
                IsPropertyDamageToOthersCovered = newClaim.IsBodilyInjuryCovered,
                IsLegalDefenseCostsCovered = newClaim.IsLegalDefenseCostsCovered,
                DamageExpense=newClaim.DamageExpense,
                LossExpense=newClaim.LossExpense,

                LiabilityExpense=newClaim.LiabilityExpense,
            };
        }


       
        

        private decimal CalculateCoverage(CreateClaimRequestDto req, PolicyDetailsModel policy)
        {
            decimal coverageAmount = 0;

            if (!string.IsNullOrEmpty(req.LossDescription) && req.LossDescription.Contains("major disaster", StringComparison.OrdinalIgnoreCase))
            {
                coverageAmount += 30000;
            }

            if (!string.IsNullOrEmpty(req.LossLocationAddress) && req.LossLocationAddress.Contains("flood-prone", StringComparison.OrdinalIgnoreCase))
            {
                coverageAmount += 20000;
            }

            policy.LossExpense = policy.CoverageLimit * 0.4m; // 40% of CoverageLimit
            policy.DamageExpense = policy.CoverageLimit * 0.4m; // 40% of CoverageLimit
            policy.LiabilityExpense = policy.CoverageLimit * 0.2m; // 20% of CoverageLimit

            decimal remainingLossExpense = policy.LossExpense;
            decimal remainingDamageExpense = policy.DamageExpense;
            decimal remainingLiabilityExpense = policy.LiabilityExpense;

            // Validation for LossExpense
            if (req.LossExpense > policy.LossExpense)
            {
                throw new ArgumentException($"Requested LossExpense ({req.LossExpense}) exceeds the policy limit ({policy.LossExpense}).");
            }

            // Validation for DamageExpense
            if (req.DamageExpense > policy.DamageExpense)
            {
                throw new ArgumentException($"Requested DamageExpense ({req.DamageExpense}) exceeds the policy limit ({policy.DamageExpense}).");
            }

            // Validation for LiabilityExpense
            if (req.LiabilityExpense > policy.LiabilityExpense)
            {
                throw new ArgumentException($"Requested LiabilityExpense ({req.LiabilityExpense}) exceeds the policy limit ({policy.LiabilityExpense}).");
            }

             decimal TempHousingPercentage = policy.LossExpense* 0.5m;
            decimal MealsPercentage = policy.LossExpense* 0.3m;      
           decimal TransportationPercentage = policy.LossExpense*0.2m; 

            // Define fixed percentages for Damage categories
             decimal WallsPercentage = 0.4m*policy.DamageExpense; 
             decimal RoofPercentage = 0.3m*policy.DamageExpense; 
             decimal ElectronicsPercentage = 0.2m* policy.DamageExpense; 
             decimal FurniturePercentage = 0.1m*policy.DamageExpense; 

            // Define fixed percentages for Liability categories
          decimal BodilyInjuryPercentage = 0.5m*policy.LiabilityExpense; 
             decimal PropertyDamagePercentage = 0.3m*policy.LiabilityExpense; 
             decimal LegalDefensePercentage = 0.2m* policy.DamageExpense; 

            // Temporary Living Expense Coverage
            decimal tempHousingAllocation = 0, mealsAllocation = 0, transportationAllocation = 0;
            if (policy.AdditionalLivingExpenseTaken && req.IsAdditionalLivingExpenseTaken)
            {
                if (policy.IsTemporaryHousingCovered && req.IsTemporaryHousingCovered)
                {
                    tempHousingAllocation = Math.Min(remainingLossExpense * TempHousingPercentage, req.LossExpense);
                }
                else
                {
                    tempHousingAllocation = 0;
                }
                if (policy.IsMealsCovered && req.IsMealsCovered)
                {
                    mealsAllocation = Math.Min(remainingLossExpense * MealsPercentage, req.LossExpense);
                }
                else
                {
                    mealsAllocation = 0;
                }
                if (policy.IsTransportationCovered && req.IsTransportationCovered)
                {
                    transportationAllocation = Math.Min(remainingLossExpense * TransportationPercentage, req.LossExpense);
                }
                else
                {
                    transportationAllocation = 0;
                }
                remainingLossExpense -= (tempHousingAllocation + mealsAllocation + transportationAllocation);
            }

            // Damage Items Coverage
            decimal wallsAllocation = 0, roofAllocation = 0, electronicsAllocation = 0, furnitureAllocation = 0;
            if (policy.IsPersonalBelongingsOrStructuralDamageTaken && req.IsPersonalBelongingsOrStructuralDamageTaken)
            {
                if (policy.IsWallsCovered && req.IsWallsCovered)
                {
                    wallsAllocation = Math.Min(remainingDamageExpense * WallsPercentage, req.DamageExpense);
                }
                else
                {
                    wallsAllocation = 0;
                }
                if (policy.IsRoofCovered && req.IsRoofCovered)
                {
                    roofAllocation = Math.Min(remainingDamageExpense * RoofPercentage, req.DamageExpense);
                }
                else
                {
                    roofAllocation = 0;
                }
                if (policy.IsElectronicsCovered && req.IsElectronicsCovered)
                {
                    electronicsAllocation = Math.Min(remainingDamageExpense * ElectronicsPercentage, req.DamageExpense);
                }
                else
                {
                    electronicsAllocation = 0;
                }
                if (policy.IsFurnitureCovered && req.IsFurnitureCovered)
                {
                    furnitureAllocation = Math.Min(remainingDamageExpense * FurniturePercentage, req.DamageExpense);
                }
                else
                {
                    furnitureAllocation = 0;
                }
                remainingDamageExpense -= (wallsAllocation + roofAllocation + electronicsAllocation + furnitureAllocation);
            }

            // Liability Items Coverage
            decimal bodilyInjuryAllocation = 0, propertyDamageAllocation = 0, legalDefenseAllocation = 0;
            if (policy.IsPersonalLiabilityTaken && req.IsPersonalLiabilityTaken)
            {
                if (policy.IsBodilyInjuryCovered && req.IsBodilyInjuryCovered)
                {
                    bodilyInjuryAllocation = Math.Min(remainingLiabilityExpense * BodilyInjuryPercentage, req.LiabilityExpense);
                }
                else
                {
                    bodilyInjuryAllocation = 0;
                }
                if (policy.IsPropertyDamageToOthersCovered && req.IsPropertyDamageToOthersCovered)
                {
                    propertyDamageAllocation = Math.Min(remainingLiabilityExpense * PropertyDamagePercentage, req.LiabilityExpense);
                }
                else
                {
                    propertyDamageAllocation = 0;
                }
                if (policy.IsLegalDefenseCostsCovered && req.IsLegalDefenseCostsCovered)
                {
                    legalDefenseAllocation = Math.Min(remainingLiabilityExpense * LegalDefensePercentage, req.LiabilityExpense);
                }
                else
                {
                    legalDefenseAllocation = 0;
                }
                remainingLiabilityExpense -= (bodilyInjuryAllocation + propertyDamageAllocation + legalDefenseAllocation);
            }

            coverageAmount = tempHousingAllocation + mealsAllocation + transportationAllocation
                       + wallsAllocation + roofAllocation + electronicsAllocation + furnitureAllocation
                       + bodilyInjuryAllocation + propertyDamageAllocation + legalDefenseAllocation;

           
            // Deduct Expense Reserve
            coverageAmount -= policy.ExpenseReserve;

            // Deduct Deductible (if not already deducted)
            if (policy.Deductible > 0)
            {
                coverageAmount -= policy.Deductible;
            }
            // Prevent negative coverage amounts
            coverageAmount = coverageAmount < 0 ? 0 : coverageAmount;

            //// Update CoverageLimit by deducting the claim amount
            //policy.CoverageLimit -= coverageAmount;
            //policy.CoverageLimit = Math.Max(policy.CoverageLimit, 0); // Ensure CoverageLimit doesn't go negative

            //// Reassign percentages based on updated CoverageLimit
            //policy.LossExpense = policy.CoverageLimit * 0.4m; // 40% of updated CoverageLimit
            //policy.DamageExpense = policy.CoverageLimit * 0.4m; // 40% of updated CoverageLimit
            //policy.LiabilityExpense = policy.CoverageLimit * 0.2m; // 20% of updated CoverageLimit

            // Return the final coverage amount

            return coverageAmount;
        }

    }
}
    

