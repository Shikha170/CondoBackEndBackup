using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CondoClaims.Model.Entity
{
    public class PolicyDetailsModel
    {
     
        [Key]
        public Guid PolicyId { get; set; } 
        //public DateTime EffectiveDate { get;set; }
        [Required]
        public DateTime ExpirationDate { get; set; } 
        [Required]
        [Range(0, double.MaxValue)]
        public decimal CoverageLimit { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DamageExpense { get; set; } // Individual damage expense

        [Range(0, double.MaxValue)]
        public decimal LiabilityExpense { get; set; } // Individual liability expense

        [Range(0, double.MaxValue)]
        public decimal LossExpense { get; set; } // Individual loss expense
        [Range(0, double.MaxValue)]
        public decimal ExpenseReserve { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
     
        public decimal Deductible { get; set; }

        [Required]
        public string ApartmentUnit { get; set; }
        public bool IsDeleted { get; set; } = false;
    
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

 
        [Required]
        public bool AdditionalLivingExpenseTaken { get; set; }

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




        public ICollection<CondoFNOLModel> Claims { get; set; }
    }
}
