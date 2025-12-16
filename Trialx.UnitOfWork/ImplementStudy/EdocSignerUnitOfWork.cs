using Trialx.Domain.EntitiesStudy;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.UnitOfWork.ImplementStudy;

public class EdocSignerUnitOfWork : IEdocSignerUnitOfWork
{
    private readonly IEdocSignerService _edocSigner;

    public EdocSignerUnitOfWork(IEdocSignerService edocSigner)
    {
        _edocSigner = edocSigner;
    }

    public async Task<ActionResponse<IEnumerable<EdocSigner>>> GetAsync(PaginationDTO pagination, ClaimsDTOs userClaimsInfo) => await _edocSigner.GetAsync(pagination, userClaimsInfo);
}