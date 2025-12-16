using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesGen;

public interface IIrbUnitOfWork
{
    Task<ActionResponse<IEnumerable<Irb>>> ComboAsync();

    Task<ActionResponse<IEnumerable<Irb>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<Irb>> GetAsync(int id);

    Task<ActionResponse<Irb>> UpdateAsync(Irb modelo);

    Task<ActionResponse<Irb>> AddAsync(Irb modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}