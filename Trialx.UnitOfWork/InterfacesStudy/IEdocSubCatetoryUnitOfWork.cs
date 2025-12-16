using Trialx.Domain.EntitiesStudy;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesStudy;

public interface IEdocSubCatetoryUnitOfWork
{
    Task<ActionResponse<IEnumerable<EdocSubCategory>>> GetAsync(PaginationDTO pagination, string username);

    Task<ActionResponse<EdocSubCategory>> GetAsync(Guid id);

    Task<ActionResponse<EdocSubCategory>> UpdateAsync(EdocSubCategory modelo);

    Task<ActionResponse<EdocSubCategory>> AddAsync(EdocSubCategory modelo, string username);

    Task<ActionResponse<bool>> DeleteAsync(Guid id);
}