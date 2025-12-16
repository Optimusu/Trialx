using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesGen;
using Trialx.UnitOfWork.InterfacesGen;

namespace Trialx.UnitOfWork.ImplementGen;

public class CroUnitOfWork : ICroUnitOfWork
{
    private readonly ICroService _croService;

    public CroUnitOfWork(ICroService croService)
    {
        _croService = croService;
    }

    public async Task<ActionResponse<IEnumerable<Cro>>> ComboAsync() => await _croService.ComboAsync();

    public async Task<ActionResponse<IEnumerable<Cro>>> GetAsync(PaginationDTO pagination) => await _croService.GetAsync(pagination);

    public async Task<ActionResponse<Cro>> GetAsync(int id) => await _croService.GetAsync(id);

    public async Task<ActionResponse<Cro>> UpdateAsync(Cro modelo) => await _croService.UpdateAsync(modelo);

    public async Task<ActionResponse<Cro>> AddAsync(Cro modelo) => await _croService.AddAsync(modelo);

    public async Task<ActionResponse<bool>> DeleteAsync(int id) => await _croService.DeleteAsync(id);
}