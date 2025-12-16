using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesStudy;

public interface IEdocCatetoryUnitOfWork
{
    Task<ActionResponse<IEnumerable<GuidItemModel>>> ComboAsync(string username);

    Task<ActionResponse<IEnumerable<EdocCategory>>> GetAsync(PaginationDTO pagination, string username);

    Task<ActionResponse<EdocCategory>> GetAsync(Guid id);

    Task<ActionResponse<EdocCategory>> UpdateAsync(EdocCategory modelo);

    Task<ActionResponse<EdocCategory>> AddAsync(EdocCategory modelo, string username);

    Task<ActionResponse<bool>> DeleteAsync(Guid id);
}