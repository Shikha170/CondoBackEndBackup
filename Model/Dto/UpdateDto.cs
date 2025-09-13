using System.ComponentModel.DataAnnotations;

namespace CondoClaims.Model.Dto
{
    public class UpdateDto
    {
        [Required]

        public Guid ClaimId { get; set; }

        [Required]

        public StatusEnum ClaimStatus { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ClaimAmount { get; set; }
        
    }
}

