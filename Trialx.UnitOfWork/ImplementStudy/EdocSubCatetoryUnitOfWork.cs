using Trialx.Domain.EntitiesStudy;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.UnitOfWork.ImplementStudy;

public class EdocSubCatetoryUnitOfWork : IEdocSubCatetoryUnitOfWork
{
    private readonly IEdocSubCatetoryService _edocCatetory;

    public EdocSubCatetoryUnitOfWork(IEdocSubCatetoryService edocCatetory)
    {
        _edocCatetory = edocCatetory;
    }

    public async Task<ActionResponse<IEnumerable<EdocSubCategory>>> GetAsync(PaginationDTO pagination, string username) => await _edocCatetory.GetAsync(pagination, username);

    public async Task<ActionResponse<EdocSubCategory>> GetAsync(Guid id) => await _edocCatetory.GetAsync(id);

    public async Task<ActionResponse<EdocSubCategory>> UpdateAsync(EdocSubCategory modelo) => await _edocCatetory.UpdateAsync(modelo);

    public async Task<ActionResponse<EdocSubCategory>> AddAsync(EdocSubCategory modelo, string username) => await _edocCatetory.AddAsync(modelo, username);

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id) => await _edocCatetory.DeleteAsync(id);
}