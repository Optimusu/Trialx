using Trialx.Domain.EntitiesStudy;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesStudy;

public interface IEdocSignerUnitOfWork
{
    Task<ActionResponse<IEnumerable<EdocSigner>>> GetAsync(PaginationDTO pagination, ClaimsDTOs userClaimsInfo);
}