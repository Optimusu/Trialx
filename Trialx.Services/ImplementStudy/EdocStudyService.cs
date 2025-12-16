using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Trial.Services.InterfacesStudy;
using Trialx.AppInfra;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.FileHelper;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.Domain.Entities;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;

namespace Trial.Services.ImplementStudy;

public class EdocStudyService : IEdocStudyService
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

    public EdocStudyService(DataContext context, IHttpContextAccessor httpContextAccessor, HttpErrorHandler httpErrorHandle,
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

    public async Task<ActionResponse<IEnumerable<EdocStudy>>> GetAsync(PaginationDTO pagination, string username)
    {
        try
        {
            User user = await _userHelper.GetUserByUserNameAsync(username);
            if (user == null)
            {
                return new ActionResponse<IEnumerable<EdocStudy>>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_AuthIdFail"]
                };
            }
            var modelo = _context.EdocStudies
                .Where(x => x.CorporationId == user.CorporationId && x.EdocSubCategoryId == pagination.GuidId).AsQueryable();

            return new ActionResponse<IEnumerable<EdocStudy>>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<EdocStudy>>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<EdocStudy>> GetAsync(Guid id)
    {
        try
        {
            var modelo = await _context.EdocStudies.FirstOrDefaultAsync(x => x.EdocStudyId == id);
            if (modelo == null)
            {
                return new ActionResponse<EdocStudy>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_IdNotFound"]
                };
            }

            List<GuidItemModel> usuarios = await _context.Usuarios
                .Include(x => x.UsuarioRoles)
                .Include(x => x.StudyUsers)
                .Where(x => x.CorporationId == modelo.CorporationId &&
                            !x.UsuarioRoles!.Any(y => y.UserType == UserType.Admin) &&
                            x!.StudyUsers!.Any(h => h.UsuarioId == x.UsuarioId && h.StudyId == modelo.StudyId))
                .Select(c => new GuidItemModel
                {
                    Name = c.FullName, // o el campo que represente el nombre visible
                    Value = c.UsuarioId
                })
                .ToListAsync();

            List<GuidItemModel> usuariosSelected = await _context.EdocSigners
                .Where(x => x.EdocStudyId == modelo.EdocStudyId)
                .Select(x => new GuidItemModel { Value = x.UsuarioId, Name = x.Usuario!.FullName })
                .ToListAsync();

            var selectedIds = new HashSet<Guid>(usuariosSelected.Select(s => s.Value));
            List<GuidItemModel> usuariosNoSelected = usuarios
                .Where(u => !selectedIds.Contains(u.Value))
                .ToList();

            modelo.SelectedUser = usuariosSelected;
            modelo.NotSelectedUser = usuariosNoSelected;
            User user = await _userHelper.GetUserByIdAsync(modelo.UserId);
            modelo.NameWhoCreatedEdoc = user.FullName;
            var DocCategory = await _context.EdocSubCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EdocSubCategoryId == modelo.EdocSubCategoryId);
            if (DocCategory == null)
            {
                return new ActionResponse<EdocStudy>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_IdNotFound"]
                };
            }

            return new ActionResponse<EdocStudy>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<EdocStudy>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<EdocStudy>> UpdateAsync(EdocStudy modelo)
    {
        try
        {
            var DocCategory = await _context.EdocSubCategories.FirstOrDefaultAsync(x => x.EdocSubCategoryId == modelo.EdocSubCategoryId);
            if (DocCategory == null)
            {
                return new ActionResponse<EdocStudy>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_IdNotFound"]
                };
            }

            var AnySigned = await _context.EdocSigners
                .Where(x => x.EdocStudyId == modelo.EdocStudyId && x.Signated == true)
                .ToListAsync();

            var TotalSigners = await _context.EdocSigners
                .Where(x => x.EdocStudyId == modelo.EdocStudyId)
                .ToListAsync();

            if (TotalSigners.Count() != modelo.SelectedUser!.Count() && AnySigned.Count() > 0)
            {
                return new ActionResponse<EdocStudy>
                {
                    WasSuccess = false,
                    Message = _localizer["NotModifiedEdocSigner"]
                };
            }

            await _transactionManager.BeginTransactionAsync();
            var extension = Path.GetExtension(modelo.FileNameOriginal);
            var mimeType = FileStorage.GetMimeTypeExtended(modelo.FileNameOriginal!);
            if (!string.IsNullOrEmpty(modelo.ImgBase64))
            {
                string guid;
                if (modelo.File == null)
                {
                    guid = Guid.NewGuid().ToString() + extension;
                }
                else
                {
                    guid = modelo.File;
                }
                var imageId = Convert.FromBase64String(modelo.ImgBase64);
                modelo.File = await _fileStorage.SaveFileAsync(imageId, guid, DocCategory.NameContainer!, modelo.FileNameOriginal!, mimeType);
            }
            if (modelo.ShowExpiration == false)
            {
                modelo.DateExpiration = null;
            }
            _context.EdocStudies.Update(modelo);
            await _transactionManager.SaveChangesAsync();

            //Para actualizar los firmantes si no hay ninguno firmado
            if (TotalSigners.Count() != modelo.SelectedUser!.Count() && AnySigned.Count() == 0)
            {
                var DelteData = _context.EdocSigners.Where(x => x.EdocStudyId == modelo.EdocStudyId);
                _context.EdocSigners.RemoveRange(DelteData);
                await _transactionManager.SaveChangesAsync();

                List<EdocSigner> ListEdocSigners = new();
                if (modelo.SelectedUser!.Count > 0)
                {
                    foreach (var item in modelo.SelectedUser)
                    {
                        EdocSigner edocSigner = new EdocSigner
                        {
                            EdocStudyId = modelo.EdocStudyId,
                            UsuarioId = item.Value,
                            Created = DateTime.Now,
                            Signated = false,
                            CorporationId = Convert.ToInt32(modelo.CorporationId)
                        };
                        ListEdocSigners.Add(edocSigner);
                    }
                    await _context.EdocSigners.AddRangeAsync(ListEdocSigners);
                    await _transactionManager.SaveChangesAsync();
                }
            }

            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<EdocStudy>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<EdocStudy>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<EdocStudy>> AddAsync(EdocStudy modelo, string username)
    {
        User user = await _userHelper.GetUserByUserNameAsync(username);
        if (user == null)
        {
            return new ActionResponse<EdocStudy>
            {
                WasSuccess = false,
                Message = _localizer["Generic_AuthIdFail"]
            };
        }
        var DocCategory = await _context.EdocSubCategories.FirstOrDefaultAsync(x => x.EdocSubCategoryId == modelo.EdocSubCategoryId);
        if (DocCategory == null)
        {
            return new ActionResponse<EdocStudy>
            {
                WasSuccess = false,
                Message = _localizer["Generic_IdNotFound"]
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            modelo.UserId = Guid.Parse(user.Id);
            modelo.CorporationId = Convert.ToInt32(user.CorporationId);
            modelo.DateCreated = DateTime.Now;
            if (modelo.ImgBase64 is not null)
            {
                var extension = Path.GetExtension(modelo.FileNameOriginal);
                var mimeType = FileStorage.GetMimeTypeExtended(modelo.FileNameOriginal!);
                string guid = Guid.NewGuid().ToString() + extension;
                var imageId = Convert.FromBase64String(modelo.ImgBase64);
                //aplicar PDFProtect
                //var fileprotected = await _pdfProtect.ApplyProtectionAsync(imageId);

                modelo.File = await _fileStorage.SaveFileAsync(imageId, guid, DocCategory.NameContainer!, modelo.FileNameOriginal!, mimeType);
            }
            await _context.EdocStudies.AddAsync(modelo);
            await _transactionManager.SaveChangesAsync();

            List<EdocSigner> ListEdocSigners = new();
            if (modelo.SelectedUser!.Count > 0)
            {
                foreach (var item in modelo.SelectedUser)
                {
                    EdocSigner edocSigner = new EdocSigner
                    {
                        EdocStudyId = modelo.EdocStudyId,
                        UsuarioId = item.Value,
                        Created = DateTime.Now,
                        Signated = false,
                        CorporationId = Convert.ToInt32(user.CorporationId)
                    };
                    ListEdocSigners.Add(edocSigner);
                }
                await _context.EdocSigners.AddRangeAsync(ListEdocSigners);
            }
            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<EdocStudy>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<EdocStudy>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id)
    {
        await _transactionManager.BeginTransactionAsync();
        try
        {
            var DataRemove = await _context.EdocStudies.FindAsync(id);
            if (DataRemove == null)
            {
                return new ActionResponse<bool>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_IdNotFound"]
                };
            }
            var DocCategory = await _context.EdocSubCategories.FirstOrDefaultAsync(x => x.EdocSubCategoryId == DataRemove.EdocSubCategoryId);
            if (DocCategory == null)
            {
                return new ActionResponse<bool>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_IdNotFound"]
                };
            }

            _context.EdocStudies.Remove(DataRemove);
            await _transactionManager.SaveChangesAsync();

            if (DataRemove.File is not null)
            {
                var deleted = await _fileStorage.RemoveFileAsync(DocCategory.NameContainer!, DataRemove.File);
                if (!deleted)
                {
                    await _transactionManager.RollbackTransactionAsync(); //rollback
                    return new ActionResponse<bool>
                    {
                        WasSuccess = false,
                        Message = _localizer["Generic_RecordDeletedNoImage"]
                    };
                }
            }

            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<bool>
            {
                WasSuccess = true,
                Result = true
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<bool>(ex); // ✅ Manejo de errores automático
        }
    }
}