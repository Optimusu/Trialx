using Trialx.Domain.EntitesSoftSec;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesSecure;
using Trialx.UnitOfWork.InterfacesSecure;

namespace Trialx.UnitOfWork.ImplementSecure;

public class UsuarioUnitOfWork : IUsuarioUnitOfWork
{
    private readonly IUsuarioService _usuarioService;

    public UsuarioUnitOfWork(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    public async Task<ActionResponse<IEnumerable<GuidItemModel>>> ComboAsync(string username) => await _usuarioService.ComboAsync(username);

    public async Task<ActionResponse<IEnumerable<Usuario>>> GetAsync(PaginationDTO pagination, string username) => await _usuarioService.GetAsync(pagination, username);

    public async Task<ActionResponse<Usuario>> GetAsync(Guid id) => await _usuarioService.GetAsync(id);

    public async Task<ActionResponse<Usuario>> UpdateAsync(Usuario modelo, string urlFront, ClaimsDTOs userClaimsInfo) => await _usuarioService.UpdateAsync(modelo, urlFront, userClaimsInfo);

    public async Task<ActionResponse<Usuario>> AddAsync(Usuario modelo, string urlFront, ClaimsDTOs userClaimsInfo) => await _usuarioService.AddAsync(modelo, urlFront, userClaimsInfo);

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id, ClaimsDTOs userClaimsInfo) => await _usuarioService.DeleteAsync(id, userClaimsInfo);
}