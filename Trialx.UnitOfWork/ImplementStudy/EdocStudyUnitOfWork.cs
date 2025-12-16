using Trial.Services.InterfacesStudy;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trial.UnitOfWork.ImplementStudy;

public class EdocStudyUnitOfWork : IEdocStudyUnitOfWork
{
    private readonly IEdocStudyService _edocStudy;

    public EdocStudyUnitOfWork(IEdocStudyService edocStudy)
    {
        _edocStudy = edocStudy;
    }

    public async Task<ActionResponse<IEnumerable<EdocStudy>>> GetAsync(PaginationDTO pagination, string username) => await _edocStudy.GetAsync(pagination, username);

    public async Task<ActionResponse<EdocStudy>> GetAsync(Guid id) => await _edocStudy.GetAsync(id);

    public async Task<ActionResponse<EdocStudy>> UpdateAsync(EdocStudy modelo) => await _edocStudy.UpdateAsync(modelo);

    public async Task<ActionResponse<EdocStudy>> AddAsync(EdocStudy modelo, string username) => await _edocStudy.AddAsync(modelo, username);

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id) => await _edocStudy.DeleteAsync(id);
}