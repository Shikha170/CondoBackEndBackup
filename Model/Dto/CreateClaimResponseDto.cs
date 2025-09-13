using System.ComponentModel.DataAnnotations;

namespace CondoClaims.Model.Dto
{
    public class CreateClaimResponseDto
    {
        public Guid? ClaimId { get; set; } // Unique identifier for the created claim

        public Guid? PolicyId { get; set; } // Associated policy ID

        public Guid? UserId { get; set; }

        public DateTime CreatedDate { get; set; } // Date when the claim was created
        public DateTime? FilingDate { get; set; } // Date of birth of the insured
        [Required]
        public DateTime ExpirationDate { get; set; }
        public decimal CoverageLimit { get; set; }

        public decimal UserClaimAmount { get; set; } // Amount the user submitted for the claim

        //Added to compare
        [Range(0, double.MaxValue)]
        public decimal DamageExpense { get; set; } // Individual damage expense

        [Range(0, double.MaxValue)]
        public decimal LiabilityExpense { get; set; } // Individual liability expense

        [Range(0, double.MaxValue)]
        public decimal LossExpense { get; set; } // Individual loss expense

        public decimal LeftDamageExpense { get; set; }

        public decimal LeftLossExpense { get; set; }

        public decimal LeftLiabilityExpense { get; set; }
        [Required]
        [Range(0, double.MaxValue)]

        public decimal Deductible { get; set; }
        [Range(0, double.MaxValue)]
        public decimal ExpenseReserve { get; set; }

        public decimal ClaimAmount { get; set; } // Amount calculated based on policy coverage


        public StatusEnum ClaimStatus { get; set; }
        public string? InsuredName { get; set; } // Full name of the insured

        public string? Email { get; set; } // Email address of the insured

        public string? ContactNumber { get; set; } // Contact number of the insured

        public string? Address { get; set; } // ZIP Code of the insured

        public string WitnessName { get; set; }

        public bool IsSelected { get; set; }    

        [Phone]
        public string WitnessContact { get; set; } // Contact number for the witness

        public string WitnessAddress { get; set; } // Address of the witness
        public string? ApartmentUnit { get; set; } // Apartment/Unit of the insured


        public string? LossDescription { get; set; } // Description of the loss

        public string LossLocationAddress { get; set; } // Location of the loss

        public List<string>? UploadPhotos { get; set; } // URLs or paths to uploaded photos

        public string? UploadDocuments { get; set; } // URLs or paths to uploaded documents

        [Required]
        public bool IsAdditionalLivingExpenseTaken { get; set; } // Indicates additional living expense claims

        [Required]
        public bool IsPersonalBelongingsOrStructuralDamageTaken { get; set; } // Indicates personal belongings/structural damage claims

        [Required]
        public bool IsPersonalLiabilityTaken { get; set; } // Indicates personal liability claims

        //for temp house
        public bool IsTemporaryHousingCovered { get; set; }
        public bool IsMealsCovered { get; set; }
        public bool IsTransportationCovered { get; set; }

        // Boolean options for LossCategoryPersonalBelongingsOrStructuralDamage
        public bool IsWallsCovered { get; set; }
        public bool IsRoofCovered { get; set; }
        public bool IsElectronicsCovered { get; set; }
        public bool IsFurnitureCovered { get; set; }

        // Boolean options for LossCategoryPersonalLiability
        public bool IsBodilyInjuryCovered { get; set; }
        public bool IsPropertyDamageToOthersCovered { get; set; }
        public bool IsLegalDefenseCostsCovered { get; set; }
    }
}
