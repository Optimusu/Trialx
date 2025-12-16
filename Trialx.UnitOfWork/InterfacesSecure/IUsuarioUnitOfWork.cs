using Trialx.Domain.EntitesSoftSec;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.UnitOfWork.InterfacesSecure;

public interface IUsuarioUnitOfWork
{
    Task<ActionResponse<IEnumerable<GuidItemModel>>> ComboAsync(string username);

    Task<ActionResponse<IEnumerable<Usuario>>> GetAsync(PaginationDTO pagination, string username);

    Task<ActionResponse<Usuario>> GetAsync(Guid id);

    Task<ActionResponse<Usuario>> UpdateAsync(Usuario modelo, string UrlFront, ClaimsDTOs userClaimsInfo);

    Task<ActionResponse<Usuario>> AddAsync(Usuario modelo, string urlFront, ClaimsDTOs userClaimsInfo);

    Task<ActionResponse<bool>> DeleteAsync(Guid id, ClaimsDTOs userClaimsInfo);
}