using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.Services.InterfacesGen;

public interface IIrbService
{
    Task<ActionResponse<IEnumerable<Irb>>> ComboAsync();

    Task<ActionResponse<IEnumerable<Irb>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<Irb>> GetAsync(int id);

    Task<ActionResponse<Irb>> UpdateAsync(Irb modelo);

    Task<ActionResponse<Irb>> AddAsync(Irb modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}