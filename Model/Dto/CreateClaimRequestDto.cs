using CondoClaims.Model.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CondoClaims.Model.Dto
{
    public class CreateClaimRequestDto
    {
      

        [Required]
        public Guid PolicyId { get; set; } // Identifier for the associated policy

        [Required]
        [MaxLength(255)]
        public string InsuredName { get; set; } // Full name of the insured

  
        [EmailAddress]
        public string Email { get; set; } // Email address

        [Required]
        [Phone]
        public string ContactNumber { get; set; } // Primary contact number

        public string ApartmentUnit { get; set; } // Apartment/Unit
        public DateTime ExpirationDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime FilingDate { get; set; } // Date of Filing form
        public string LossDescription { get; set; } // Description of the loss


        public string LossLocationAddress { get; set; } // Address of the loss location
       
        public StatusEnum ClaimStatus { get; set; }
       

      
        [Required]
        public List<string>? UploadPhotos { get; set; } // URLs or paths to uploaded photos

        public string? UploadDocuments { get; set; } // URLs or paths to uploaded documents


        public string WitnessName { get; set; } // Name of a witness, if available

        [Phone]
        public string WitnessContact { get; set; } // Contact number for the witness

        public string WitnessAddress { get; set; } // Address of the witness

        [Range(0, double.MaxValue)]
        public decimal UserClaimAmount { get; set; }
        //Added to compare
        [Range(0, double.MaxValue)]
        public decimal DamageExpense { get; set; } // Individual damage expense

        [Range(0, double.MaxValue)]
        public decimal LiabilityExpense { get; set; } // Individual liability expense

        [Range(0, double.MaxValue)]
        public decimal LossExpense { get; set; } // Individual loss expense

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
