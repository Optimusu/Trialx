using Trialx.Domain.Dashboard;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesGeneralPoints;

public interface IGeneralPointUnitOfWork
{
    Task<ActionResponse<DashBoardData>> DashBoardAsync(ClaimsDTOs claimsDTOs);

    Task<ActionResponse<StudyUserDTO>> StudyUsuariosAsync(Guid id, ClaimsDTOs claimsDTOs);

    Task<ActionResponse<IEnumerable<GuidItemModel>>> UsuariosFullAsync(Guid id, string username);

    Task<ActionResponse<IEnumerable<IntItemModel>>> ComboAsync();
}