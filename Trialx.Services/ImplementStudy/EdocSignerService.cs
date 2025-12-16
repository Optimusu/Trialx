using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Trialx.AppInfra;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.Extensions;
using Trialx.AppInfra.FileHelper;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.Domain.EntitesSoftSec;
using Trialx.Domain.Entities;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;

namespace Trialx.Services.ImplementStudy;

public class EdocSignerService : IEdocSignerService
{
    private readonly DataContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITransactionManager _transactionManager;
    private readonly HttpErrorHandler _httpErrorHandler;
    private readonly IFileStorage _fileStorage;
    private readonly IUserHelper _userHelper;
    private readonly IPdfProtect _pdfProtect;
    private readonly IStringLocalizer _localizer;

    public EdocSignerService(DataContext context, IHttpContextAccessor httpContextAccessor, HttpErrorHandler httpErrorHandle,
        ITransactionManager transactionManager, IFileStorage fileStorage, IStringLocalizer localizer,
        IUserHelper userHelper, IPdfProtect pdfProtect)
    {
        _context = context;
        _httpErrorHandler = httpErrorHandle;
        _httpContextAccessor = httpContextAccessor;
        _transactionManager = transactionManager;
        _fileStorage = fileStorage;
        _userHelper = userHelper;
        _pdfProtect = pdfProtect;
        _localizer = localizer;
    }

    public async Task<ActionResponse<IEnumerable<EdocSigner>>> GetAsync(PaginationDTO pagination, ClaimsDTOs userClaimsInfo)
    {
        try
        {
            User user = await _userHelper.GetUserByUserNameAsync(userClaimsInfo.UserName);
            if (user == null)
            {
                return new ActionResponse<IEnumerable<EdocSigner>>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_InvalidCredentials)]
                };
            }

            IQueryable<EdocSigner> queryable;

            if (userClaimsInfo.Role == "Administrator")
            {
                queryable = _context.EdocSigners
                    .Include(x => x.EdocStudy).ThenInclude(x => x!.EdocSubCategory).ThenInclude(x => x!.Study)
                    .Include(x => x.Usuario)
                    .Where(x => x.CorporationId == user.CorporationId && x.Signated == false).AsQueryable();
            }
            else
            {
                Usuario? usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.UserName == user.UserName && x.Email == user.Email);
                if (usuario == null)
                {
                    return new ActionResponse<IEnumerable<EdocSigner>>
                    {
                        WasSuccess = false,
                        Message = _localizer[nameof(Resource.Generic_InvalidCredentials)]
                    };
                }
                queryable = _context.EdocSigners
                    .Include(x => x.EdocStudy).ThenInclude(x => x!.EdocSubCategory).ThenInclude(x => x!.Study)
                    .Include(x => x.Usuario)
                    .Where(x => x.CorporationId == user.CorporationId && x.UsuarioId == usuario.UsuarioId && x.Signated == false).AsQueryable();
            }
            await _httpContextAccessor.HttpContext!.InsertParameterPagination(queryable, pagination.RecordsNumber);
            var modelo = await queryable.OrderBy(x => x.Created).Paginate(pagination).ToListAsync();

            return new ActionResponse<IEnumerable<EdocSigner>>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<EdocSigner>>(ex);
        }
    }
}