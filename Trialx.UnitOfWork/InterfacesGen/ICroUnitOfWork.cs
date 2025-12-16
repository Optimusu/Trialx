using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesGen;

public interface ICroUnitOfWork
{
    Task<ActionResponse<IEnumerable<Cro>>> ComboAsync();

    Task<ActionResponse<IEnumerable<Cro>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<Cro>> GetAsync(int id);

    Task<ActionResponse<Cro>> UpdateAsync(Cro modelo);

    Task<ActionResponse<Cro>> AddAsync(Cro modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}