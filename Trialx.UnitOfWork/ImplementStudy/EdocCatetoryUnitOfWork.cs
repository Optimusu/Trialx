using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.UnitOfWork.ImplementStudy;

public class EdocCatetoryUnitOfWork : IEdocCatetoryUnitOfWork
{
    private readonly IEdocCatetoryService _edocCatetory;

    public EdocCatetoryUnitOfWork(IEdocCatetoryService edocCatetory)
    {
        _edocCatetory = edocCatetory;
    }

    public async Task<ActionResponse<IEnumerable<GuidItemModel>>> ComboAsync(string username) => await _edocCatetory.ComboAsync(username);

    public async Task<ActionResponse<IEnumerable<EdocCategory>>> GetAsync(PaginationDTO pagination, string username) => await _edocCatetory.GetAsync(pagination, username);

    public async Task<ActionResponse<EdocCategory>> GetAsync(Guid id) => await _edocCatetory.GetAsync(id);

    public async Task<ActionResponse<EdocCategory>> UpdateAsync(EdocCategory modelo) => await _edocCatetory.UpdateAsync(modelo);

    public async Task<ActionResponse<EdocCategory>> AddAsync(EdocCategory modelo, string username) => await _edocCatetory.AddAsync(modelo, username);

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id) => await _edocCatetory.DeleteAsync(id);
}