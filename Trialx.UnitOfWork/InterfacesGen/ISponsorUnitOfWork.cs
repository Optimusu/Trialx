using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesGen;

public interface ISponsorUnitOfWork
{
    Task<ActionResponse<IEnumerable<Sponsor>>> ComboAsync();

    Task<ActionResponse<IEnumerable<Sponsor>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<Sponsor>> GetAsync(int id);

    Task<ActionResponse<Sponsor>> UpdateAsync(Sponsor modelo);

    Task<ActionResponse<Sponsor>> AddAsync(Sponsor modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}