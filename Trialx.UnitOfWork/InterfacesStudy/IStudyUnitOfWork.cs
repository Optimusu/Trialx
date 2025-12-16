using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesStudy;

public interface IStudyUnitOfWork
{
    Task<ActionResponse<StudyUserDTO>> SaveStudyUsersAsync(StudyUserDTO modelo, ClaimsDTOs claimsDTOs);

    Task<ActionResponse<IEnumerable<IntItemModel>>> ComboAsync();

    Task<ActionResponse<IEnumerable<Study>>> GetAsync(PaginationDTO pagination, string username);

    Task<ActionResponse<Study>> GetAsync(Guid id);

    Task<ActionResponse<Study>> UpdateAsync(Study modelo);

    Task<ActionResponse<Study>> AddAsync(Study modelo, string username);

    Task<ActionResponse<bool>> DeleteAsync(Guid id);
}