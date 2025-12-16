using Trialx.Domain.EntitiesGen;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesGen;
using Trialx.UnitOfWork.InterfacesGen;

namespace Trialx.UnitOfWork.ImplementGen;

public class IndicationUnitOfWork : IIndicationUnitOfWork
{
    private readonly IIndicationService _indicationService;

    public IndicationUnitOfWork(IIndicationService indicationService)
    {
        _indicationService = indicationService;
    }

    public async Task<ActionResponse<IEnumerable<Indication>>> ComboAsync() => await _indicationService.ComboAsync();

    public async Task<ActionResponse<IEnumerable<Indication>>> GetAsync(PaginationDTO pagination) => await _indicationService.GetAsync(pagination);

    public async Task<ActionResponse<Indication>> GetAsync(int id) => await _indicationService.GetAsync(id);

    public async Task<ActionResponse<Indication>> UpdateAsync(Indication modelo) => await _indicationService.UpdateAsync(modelo);

    public async Task<ActionResponse<Indication>> AddAsync(Indication modelo) => await _indicationService.AddAsync(modelo);

    public async Task<ActionResponse<bool>> DeleteAsync(int id) => await _indicationService.DeleteAsync(id);
}