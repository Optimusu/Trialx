using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesGen;

public interface IEnrollingUnitOfWork
{
    Task<ActionResponse<IEnumerable<Enrolling>>> ComboAsync();

    Task<ActionResponse<IEnumerable<Enrolling>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<Enrolling>> GetAsync(int id);

    Task<ActionResponse<Enrolling>> UpdateAsync(Enrolling modelo);

    Task<ActionResponse<Enrolling>> AddAsync(Enrolling modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}