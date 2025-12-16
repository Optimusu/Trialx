using Trialx.Domain.EntitesSoftSec;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trialx.Services.InterfacesSecure;

public interface IUsuarioService
{
    Task<ActionResponse<IEnumerable<GuidItemModel>>> ComboAsync(string email);

    Task<ActionResponse<IEnumerable<Usuario>>> GetAsync(PaginationDTO pagination, string Email);

    Task<ActionResponse<Usuario>> GetAsync(Guid id);

    Task<ActionResponse<Usuario>> UpdateAsync(Usuario modelo, string UrlFront, ClaimsDTOs userClaimsInfo);

    Task<ActionResponse<Usuario>> AddAsync(Usuario modelo, string urlFront, ClaimsDTOs userClaimsInfo);

    Task<ActionResponse<bool>> DeleteAsync(Guid id, ClaimsDTOs userClaimsInfo);
}