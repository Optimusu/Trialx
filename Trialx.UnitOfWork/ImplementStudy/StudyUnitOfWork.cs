using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.UnitOfWork.ImplementStudy;

public class StudyUnitOfWork : IStudyUnitOfWork
{
    private readonly IStudyService _studyService;

    public StudyUnitOfWork(IStudyService studyService)
    {
        _studyService = studyService;
    }

    public async Task<ActionResponse<StudyUserDTO>> SaveStudyUsersAsync(StudyUserDTO modelo, ClaimsDTOs claimsDTOs) => await _studyService.SaveStudyUsersAsync(modelo, claimsDTOs);

    public async Task<ActionResponse<IEnumerable<IntItemModel>>> ComboAsync() => await _studyService.ComboAsync();

    public async Task<ActionResponse<IEnumerable<Study>>> GetAsync(PaginationDTO pagination, string username) => await _studyService.GetAsync(pagination, username);

    public async Task<ActionResponse<Study>> GetAsync(Guid id) => await _studyService.GetAsync(id);

    public async Task<ActionResponse<Study>> UpdateAsync(Study modelo) => await _studyService.UpdateAsync(modelo);

    public async Task<ActionResponse<Study>> AddAsync(Study modelo, string username) => await _studyService.AddAsync(modelo, username);

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id) => await _studyService.DeleteAsync(id);
}