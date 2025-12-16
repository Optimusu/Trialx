using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Trialx.AppInfra;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.FileHelper;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.Domain.Dashboard;
using Trialx.Domain.Entities;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.Domain.Resources;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesGeneralPoints;

namespace Trial.Services.ImplementStudy;

public class GeneralPointService : IGeneralPointService
{
    private readonly DataContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITransactionManager _transactionManager;
    private readonly HttpErrorHandler _httpErrorHandler;
    private readonly IFileStorage _fileStorage;
    private readonly IUserHelper _userHelper;
    private readonly IPdfProtect _pdfProtect;
    private readonly ImgSetting _imgOption;
    private readonly IStringLocalizer _localizer;

    public GeneralPointService(DataContext context, IHttpContextAccessor httpContextAccessor, HttpErrorHandler httpErrorHandle,
        ITransactionManager transactionManager, IFileStorage fileStorage, IStringLocalizer localizer,
        IUserHelper userHelper, IOptions<ImgSetting> ImgOption, IPdfProtect pdfProtect)
    {
        _context = context;
        _httpErrorHandler = httpErrorHandle;
        _httpContextAccessor = httpContextAccessor;
        _transactionManager = transactionManager;
        _fileStorage = fileStorage;
        _userHelper = userHelper;
        _pdfProtect = pdfProtect;
        _imgOption = ImgOption.Value;
        _localizer = localizer;
    }

    //Para enviar datos generales al Dashboard
    public async Task<ActionResponse<DashBoardData>> DashBoardAsync(ClaimsDTOs claimsDTOs)
    {
        try
        {
            User user = await _userHelper.GetUserByIdAsync(Guid.Parse(claimsDTOs.Id));
            if (user == null)
            {
                return new ActionResponse<DashBoardData>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_InvalidCredentials)]
                };
            }

            DashBoardData modelo = new();

            if (claimsDTOs.Role != "Administrator")
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.UserName == user.UserName && x.Email == user.Email);
                if (usuario == null)
                {
                    return new ActionResponse<DashBoardData>
                    {
                        WasSuccess = false,
                        Message = _localizer[nameof(Resource.Generic_InvalidCredentials)]
                    };
                }

                var CantEdocSigners = await _context.EdocSigners
                    .Where(x => x.CorporationId == claimsDTOs.CorporationId && x.Signated == false && x.UsuarioId == usuario.UsuarioId)
                    .CountAsync();

                modelo = new() { SignatureEdocs = CantEdocSigners };
            }
            else
            {
                var CantEdocSigners = await _context.EdocSigners
                    .Where(x => x.CorporationId == claimsDTOs.CorporationId && x.Signated == false)
                    .CountAsync();
                modelo = new() { SignatureEdocs = CantEdocSigners };
            }

            return new ActionResponse<DashBoardData>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<DashBoardData>(ex);
        }
    }

    //Estos son los usuarios completos para asignar a un estudio
    public async Task<ActionResponse<StudyUserDTO>> StudyUsuariosAsync(Guid id, ClaimsDTOs claimsDTOs)
    {
        try
        {
            List<GuidItemModel> usuarios = await _context.Usuarios
                .Include(x => x.UsuarioRoles)
                .Where(x => x.CorporationId == claimsDTOs.CorporationId &&
                            !x.UsuarioRoles!.Any(y => y.UserType == UserType.Admin))
                .Select(c => new GuidItemModel
                {
                    Name = c.FullName, // o el campo que represente el nombre visible
                    Value = c.UsuarioId
                })
                .ToListAsync();

            List<GuidItemModel> usuariosSelected = await _context.StudyUsers
                .Where(x => x.StudyId == id)
                .Select(x => new GuidItemModel { Value = x.UsuarioId, Name = x.Usuario!.FullName })
                .ToListAsync();

            var selectedIds = new HashSet<Guid>(usuariosSelected.Select(s => s.Value));
            List<GuidItemModel> usuariosNoSelected = usuarios
                .Where(u => !selectedIds.Contains(u.Value))
                .ToList();

            StudyUserDTO modelo = new StudyUserDTO();
            modelo.SelectedUser = usuariosSelected;
            modelo.NotSelectedUser = usuariosNoSelected;
            User user = await _userHelper.GetUserByIdAsync(Guid.Parse(claimsDTOs.Id));

            return new ActionResponse<StudyUserDTO>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<StudyUserDTO>(ex);
        }
    }

    public async Task<ActionResponse<IEnumerable<GuidItemModel>>> UsuariosFullAsync(Guid id, string username)
    {
        try
        {
            User user = await _userHelper.GetUserByUserNameAsync(username);
            if (user == null)
            {
                return new ActionResponse<IEnumerable<GuidItemModel>>
                {
                    WasSuccess = false,
                    Message = "Problemas para Conseguir el Usuario"
                };
            }

            // Supongamos que tienes acceso a un DbContext o servicio que devuelve las categorías
            var usuarios = await _context.Usuarios
                .Include(x => x.UsuarioRoles)
                .Include(x => x.StudyUsers)
                .Where(x => x.CorporationId == user.CorporationId &&
                            !x.UsuarioRoles!.Any(y => y.UserType == UserType.Admin) &&
                             x.StudyUsers!.Any(h => h.UsuarioId == x.UsuarioId && h.StudyId == id))
                .Select(c => new GuidItemModel
                {
                    Name = c.FullName, // o el campo que represente el nombre visible
                    Value = c.UsuarioId
                })
                .ToListAsync();

            return new ActionResponse<IEnumerable<GuidItemModel>>
            {
                WasSuccess = true,
                Result = usuarios
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<GuidItemModel>>(ex);
        }
    }

    public async Task<ActionResponse<IEnumerable<IntItemModel>>> ComboAsync()
    {
        try
        {
            List<IntItemModel> list = Enum.GetValues(typeof(EdocStatus)).Cast<EdocStatus>().Select(c => new IntItemModel()
            {
                Name = c.ToString(),
                Value = (int)c
            }).ToList();

            list.Insert(0, new IntItemModel
            {
                Name = _localizer[nameof(Resource.Select_B_EdocStatus)],
                Value = 0
            });

            return new ActionResponse<IEnumerable<IntItemModel>>
            {
                WasSuccess = true,
                Result = list
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<IntItemModel>>(ex);
        }
    }
}