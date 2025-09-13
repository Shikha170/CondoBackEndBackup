using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CondoClaims.Model.Entity
{
    public class CondoFNOLModel
    {
        [Key]
        public Guid ClaimId { get; set; }
        [Required]
        public Guid PolicyId { get; set; }


        [Required]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string InsuredName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string ContactNumber { get; set; }

        [Required]
        [MaxLength(255)]
        public string ApartmentUnit { get; set; }
        public string LossDescription { get; set; }

        [Required]
        [MaxLength(255)]
        public string LossLocationAddress { get; set; }


        [DataType(DataType.Date)]
        public DateTime FilingDate { get; set; }

        public List<string>? UploadPhotos { get; set; }

        public string? UploadDocuments { get; set; }

        public string WitnessName { get; set; }

        [Phone]
        public string WitnessContact { get; set; }

        public string WitnessAddress { get; set; }

        public decimal UserClaimAmount { get; set; }
        //Addded to check

        [Range(0, double.MaxValue)]
        public decimal DamageExpense { get; set; } // Individual damage expense

        [Range(0, double.MaxValue)]
        public decimal LiabilityExpense { get; set; } // Individual liability expense

        [Range(0, double.MaxValue)]
        public decimal LossExpense { get; set; } // Individual loss expense

        public decimal ClaimAmount { get; set; }
        public StatusEnum ClaimStatus { get; set; }

        public bool IsSelected { get; set; }

        public bool IsDeleted { get; set; }
        [Required]
        public bool IsAdditionalLivingExpenseTaken { get; set; }

        [Required]
        public bool IsPersonalBelongingsOrStructuralDamageTaken { get; set; }

        [Required]
        public bool IsPersonalLiabilityTaken { get; set; }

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

        public ICollection<Notification> Notifications { get; set; }
    }
}
