using CondoClaims.Model.Dto;
using CondoClaims.Model.Entity;

namespace CondoClaims.Services
{
    public interface IClaimService
    {
        Task<CreateClaimResponseDto> CalculateCoverageAndCreateFNOLAsync(CreateClaimRequestDto req , Guid UserId);
    }
}
