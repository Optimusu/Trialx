using Trialx.Domain.Dashboard;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesGeneralPoints;
using Trialx.UnitOfWork.InterfacesGeneralPoints;

namespace Trialx.UnitOfWork.ImplementGeneralPoints;

public class GeneralPointUnitOfWork : IGeneralPointUnitOfWork
{
    private readonly IGeneralPointService _service;

    public GeneralPointUnitOfWork(IGeneralPointService service)
    {
        _service = service;
    }

    public async Task<ActionResponse<DashBoardData>> DashBoardAsync(ClaimsDTOs claimsDTOs) => await _service.DashBoardAsync(claimsDTOs);

    public async Task<ActionResponse<StudyUserDTO>> StudyUsuariosAsync(Guid id, ClaimsDTOs claimsDTOs) => await _service.StudyUsuariosAsync(id, claimsDTOs);

    public async Task<ActionResponse<IEnumerable<GuidItemModel>>> UsuariosFullAsync(Guid id, string username) => await _service.UsuariosFullAsync(id, username);

    public async Task<ActionResponse<IEnumerable<IntItemModel>>> ComboAsync() => await _service.ComboAsync();
}