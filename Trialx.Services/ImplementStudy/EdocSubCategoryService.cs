using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Trialx.AppInfra;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.AppInfra.Validations;
using Trialx.Domain.Entities;
using Trialx.Domain.EntitiesStudy;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;

namespace Trialx.Services.ImplementStudy;

public class EdocSubCategoryService : IEdocSubCatetoryService
{
    private readonly DataContext _context;
    private readonly ITransactionManager _transactionManager;
    private readonly HttpErrorHandler _httpErrorHandler;
    private readonly IStringLocalizer _localizer;
    private readonly IUserHelper _userHelper;

    public EdocSubCategoryService(DataContext context,
        ITransactionManager transactionManager, HttpErrorHandler httpErrorHandler,
        IStringLocalizer localizer, IUserHelper userHelper)
    {
        _context = context;
        _transactionManager = transactionManager;
        _httpErrorHandler = httpErrorHandler;
        _localizer = localizer;
        _userHelper = userHelper;
    }

    public async Task<ActionResponse<IEnumerable<EdocSubCategory>>> GetAsync(PaginationDTO pagination, string username)
    {
        try
        {
            User user = await _userHelper.GetUserByUserNameAsync(username);
            if (user == null)
            {
                return new ActionResponse<IEnumerable<EdocSubCategory>>
                {
                    WasSuccess = false,
                    Message = "Problemas para Conseguir el Usuario"
                };
            }

            var queryable = _context.EdocSubCategories
                .Where(x => x.CorporationId == user.CorporationId && x.EdocCategoryId == pagination.GuidId).OrderBy(x => x.Name).AsQueryable();

            return new ActionResponse<IEnumerable<EdocSubCategory>>
            {
                WasSuccess = true,
                Result = queryable
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<EdocSubCategory>>(ex); //Manejo de errores automático
        }
    }

    public async Task<ActionResponse<EdocSubCategory>> GetAsync(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return new ActionResponse<EdocSubCategory>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_InvalidId"]
                };
            }
            var modelo = await _context.EdocSubCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EdocSubCategoryId == id);
            if (modelo == null)
            {
                return new ActionResponse<EdocSubCategory>
                {
                    WasSuccess = false,
                    Message = "Problemas para Enconstrar el Registro Indicado"
                };
            }

            return new ActionResponse<EdocSubCategory>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<EdocSubCategory>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<EdocSubCategory>> UpdateAsync(EdocSubCategory modelo)
    {
        if (modelo == null || modelo.EdocSubCategoryId == Guid.Empty)
        {
            return new ActionResponse<EdocSubCategory>
            {
                WasSuccess = false,
                Message = _localizer["Generic_InvalidId"]
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            _context.EdocSubCategories.Update(modelo);

            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<EdocSubCategory>
            {
                WasSuccess = true,
                Result = modelo,
                Message = _localizer["Generic_Success"]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<EdocSubCategory>(ex); //Manejo de errores automático
        }
    }

    public async Task<ActionResponse<EdocSubCategory>> AddAsync(EdocSubCategory modelo, string username)
    {
        User user = await _userHelper.GetUserByUserNameAsync(username);
        if (user == null)
        {
            return new ActionResponse<EdocSubCategory>
            {
                WasSuccess = false,
                Message = _localizer["Generic_AuthIdFail"]
            };
        }

        modelo.CorporationId = Convert.ToInt32(user.CorporationId);

        if (!ValidatorModel.IsValid(modelo, out var errores))
        {
            return new ActionResponse<EdocSubCategory>
            {
                WasSuccess = false,
                Message = _localizer["Generic_InvalidModel"] //Clave multilenguaje para modelo nulo
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            _context.EdocSubCategories.Add(modelo);
            await _transactionManager.SaveChangesAsync();

            // Capturar el Guid generado para crear el Contenedor de la SubCategoria
            Guid idGenerado = modelo.EdocSubCategoryId;
            string idFormateado = idGenerado.ToString()
                                            .Replace("-", "")
                                            .Replace(" ", "")
                                            .ToLowerInvariant();
            modelo.NameContainer = $"subedoc{idFormateado}";
            _context.EdocSubCategories.Update(modelo);
            await _transactionManager.SaveChangesAsync();

            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<EdocSubCategory>
            {
                WasSuccess = true,
                Result = modelo,
                Message = _localizer["Generic_Success"]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<EdocSubCategory>(ex); //Manejo de errores automático
        }
    }

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id)
    {
        await _transactionManager.BeginTransactionAsync();
        try
        {
            var DataRemove = await _context.EdocSubCategories.FindAsync(id);
            if (DataRemove == null)
            {
                return new ActionResponse<bool>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_IdNotFound"]
                };
            }

            _context.EdocSubCategories.Remove(DataRemove);

            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<bool>
            {
                WasSuccess = true,
                Result = true,
                Message = _localizer["Generic_Success"]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<bool>(ex); //Manejo de errores automático
        }
    }
}