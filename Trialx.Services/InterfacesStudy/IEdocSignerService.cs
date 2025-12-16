using Trialx.Domain.EntitiesStudy;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.Services.InterfacesStudy;

public interface IEdocSignerService
{
    Task<ActionResponse<IEnumerable<EdocSigner>>> GetAsync(PaginationDTO pagination, ClaimsDTOs userClaimsInfo);
}