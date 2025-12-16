using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesGen;

public interface ITherapeuticAreaUnitOfWork
{
    Task<ActionResponse<IEnumerable<TherapeuticArea>>> ComboAsync();

    Task<ActionResponse<IEnumerable<TherapeuticArea>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<TherapeuticArea>> GetAsync(int id);

    Task<ActionResponse<TherapeuticArea>> UpdateAsync(TherapeuticArea modelo);

    Task<ActionResponse<TherapeuticArea>> AddAsync(TherapeuticArea modelo);

    Task<ActionResponse<bool>> DeleteAsync(int id);
}