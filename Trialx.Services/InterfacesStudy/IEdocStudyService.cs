using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;

namespace Trial.Services.InterfacesStudy;

public interface IEdocStudyService
{
    Task<ActionResponse<IEnumerable<EdocStudy>>> GetAsync(PaginationDTO pagination, string username);

    Task<ActionResponse<EdocStudy>> GetAsync(Guid id);

    Task<ActionResponse<EdocStudy>> UpdateAsync(EdocStudy modelo);

    Task<ActionResponse<EdocStudy>> AddAsync(EdocStudy modelo, string username);

    Task<ActionResponse<bool>> DeleteAsync(Guid id);
}