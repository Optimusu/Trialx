using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Trialx.AppInfra;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.Extensions;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.AppInfra.Validations;
using Trialx.Domain.EntitiesGen;
using Trialx.Domain.Resources;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesGen;

namespace Trialx.Services.ImplementGen;

public class TherapeuticAreaService : ITherapeuticAreaService
{
    private readonly DataContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITransactionManager _transactionManager;
    private readonly HttpErrorHandler _httpErrorHandler;
    private readonly IStringLocalizer _localizer;
    private readonly IUserHelper _userHelper;

    public TherapeuticAreaService(DataContext context, IHttpContextAccessor httpContextAccessor,
        ITransactionManager transactionManager, HttpErrorHandler httpErrorHandler,
        IStringLocalizer localizer, IUserHelper userHelper)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _transactionManager = transactionManager;
        _httpErrorHandler = httpErrorHandler;
        _localizer = localizer;
        _userHelper = userHelper;
    }

    public async Task<ActionResponse<IEnumerable<TherapeuticArea>>> ComboAsync()
    {
        try
        {
            List<TherapeuticArea> ListModel = await _context.TherapeuticAreas.Where(x => x.Active).ToListAsync();
            // Insertar el elemento neutro al inicio
            var defaultItem = new TherapeuticArea
            {
                TherapeuticAreaId = 0,
                Name = _localizer[nameof(Resource.Select_B_Area)],
                Active = true
            };
            ListModel.Insert(0, defaultItem);

            return new ActionResponse<IEnumerable<TherapeuticArea>>
            {
                WasSuccess = true,
                Result = ListModel
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<TherapeuticArea>>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<IEnumerable<TherapeuticArea>>> GetAsync(PaginationDTO pagination)
    {
        try
        {
            var queryable = _context.TherapeuticAreas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Filter))
            {
                //Busqueda grandes mateniendo los indices de los campos, campo Esta Collation CI para Case Insensitive
                queryable = queryable.Where(u => EF.Functions.Like(u.Name, $"%{pagination.Filter}%"));
            }
            await _httpContextAccessor.HttpContext!.InsertParameterPagination(queryable, pagination.RecordsNumber);
            var modelo = await queryable.OrderBy(x => x.Name).Paginate(pagination).ToListAsync();

            return new ActionResponse<IEnumerable<TherapeuticArea>>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<TherapeuticArea>>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<TherapeuticArea>> GetAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return new ActionResponse<TherapeuticArea>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_InvalidId)]
                };
            }
            var modelo = await _context.TherapeuticAreas
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TherapeuticAreaId == id);
            if (modelo == null)
            {
                return new ActionResponse<TherapeuticArea>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_RegisterNotFound)]
                };
            }

            return new ActionResponse<TherapeuticArea>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<TherapeuticArea>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<TherapeuticArea>> UpdateAsync(TherapeuticArea modelo)
    {
        if (modelo == null || modelo.TherapeuticAreaId <= 0)
        {
            return new ActionResponse<TherapeuticArea>
            {
                WasSuccess = false,
                Message = _localizer[nameof(Resource.Generic_InvalidId)]
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            _context.TherapeuticAreas.Update(modelo);

            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<TherapeuticArea>
            {
                WasSuccess = true,
                Result = modelo,
                Message = _localizer[nameof(Resource.Generic_Success)]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<TherapeuticArea>(ex); //Manejo de errores automático
        }
    }

    public async Task<ActionResponse<TherapeuticArea>> AddAsync(TherapeuticArea modelo)
    {
        if (!ValidatorModel.IsValid(modelo, out var errores))
        {
            return new ActionResponse<TherapeuticArea>
            {
                WasSuccess = false,
                Message = _localizer[nameof(Resource.Generic_InvalidModel)]
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            _context.TherapeuticAreas.Add(modelo);
            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<TherapeuticArea>
            {
                WasSuccess = true,
                Result = modelo,
                Message = _localizer[nameof(Resource.Generic_Success)]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<TherapeuticArea>(ex); // ✅ Manejo de errores automático
        }
    }

    public async Task<ActionResponse<bool>> DeleteAsync(int id)
    {
        await _transactionManager.BeginTransactionAsync();
        try
        {
            var DataRemove = await _context.TherapeuticAreas.FindAsync(id);
            if (DataRemove == null)
            {
                return new ActionResponse<bool>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_IdNotFound)]
                };
            }

            _context.TherapeuticAreas.Remove(DataRemove);

            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<bool>
            {
                WasSuccess = true,
                Result = true,
                Message = _localizer[nameof(Resource.Generic_Success)]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<bool>(ex); // ✅ Manejo de errores automático
        }
    }
}