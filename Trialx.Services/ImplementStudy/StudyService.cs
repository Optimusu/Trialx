using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Trialx.AppInfra;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.Extensions;
using Trialx.AppInfra.Mappings;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.AppInfra.Validations;
using Trialx.Domain.Entities;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.Domain.Resources;
using Trialx.DomainLogic.Pagination;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.TrialxResponse;
using Trialx.Services.InterfacesStudy;

namespace Trialx.Services.ImplementStudy;

public class StudyService : IStudyService
{
    private readonly DataContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITransactionManager _transactionManager;
    private readonly HttpErrorHandler _httpErrorHandler;
    private readonly IStringLocalizer _localizer;
    private readonly IUserHelper _userHelper;
    private readonly IMapperService _mapperService;

    public StudyService(DataContext context, IHttpContextAccessor httpContextAccessor,
        ITransactionManager transactionManager, HttpErrorHandler httpErrorHandler,
        IStringLocalizer localizer, IUserHelper userHelper, IMapperService mapperService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _transactionManager = transactionManager;
        _httpErrorHandler = httpErrorHandler;
        _localizer = localizer;
        _userHelper = userHelper;
        _mapperService = mapperService;
    }

    public async Task<ActionResponse<StudyUserDTO>> SaveStudyUsersAsync(StudyUserDTO modelo, ClaimsDTOs claimsDTOs)
    {
        try
        {
            User user = await _userHelper.GetUserByIdAsync(Guid.Parse(claimsDTOs.Id));
            if (user == null)
            {
                return new ActionResponse<StudyUserDTO>
                {
                    WasSuccess = false,
                    Message = _localizer["Generic_AuthIdFail"]
                };
            }

            if (modelo.SelectedUser!.Count == 0)
            {
                return new ActionResponse<StudyUserDTO>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.ListEmpty)]
                };
            }

            await _transactionManager.BeginTransactionAsync();

            var DeleteData = await _context.StudyUsers.Where(x => x.StudyId == modelo.StudyId).ToListAsync();
            if (DeleteData.Count() > 0)
            {
                _context.StudyUsers.RemoveRange(DeleteData);
                await _transactionManager.SaveChangesAsync();
            }

            List<StudyUser> ListStudyUsers = new();
            foreach (var item in modelo.SelectedUser!)
            {
                StudyUser studyUser = new StudyUser
                {
                    StudyId = modelo.StudyId,
                    UsuarioId = item.Value,
                    CorporationId = Convert.ToInt32(claimsDTOs.CorporationId)
                };
                ListStudyUsers.Add(studyUser);
            }
            await _context.StudyUsers.AddRangeAsync(ListStudyUsers);
            await _transactionManager.SaveChangesAsync();

            await _transactionManager.CommitTransactionAsync();
            return new ActionResponse<StudyUserDTO>
            {
                WasSuccess = true,
                Message = _localizer[nameof(Resource.msg_CreateSuccessTitle)]
            };
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<ActionResponse<IEnumerable<IntItemModel>>> ComboAsync()
    {
        try
        {
            List<IntItemModel> list = Enum.GetValues(typeof(TrialPhase)).Cast<TrialPhase>().Select(c => new IntItemModel()
            {
                Name = c.ToString(),
                Value = (int)c
            }).ToList();

            list.Insert(0, new IntItemModel
            {
                Name = _localizer[nameof(Resource.Select_B_Phase)],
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

    public async Task<ActionResponse<IEnumerable<Study>>> GetAsync(PaginationDTO pagination, string username)
    {
        try
        {
            User user = await _userHelper.GetUserByUserNameAsync(username);
            if (user == null)
            {
                return new ActionResponse<IEnumerable<Study>>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_InvalidCredentials)]
                };
            }

            var queryable = _context.Studies
                .Include(x => x.EdocCategories)
                .Where(x => x.CorporationId == user.CorporationId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(pagination.Filter))
            {
                //Busqueda grandes mateniendo los indices de los campos, campo Esta Collation CI para Case Insensitive
                queryable = queryable.Where(u => EF.Functions.Like(u.Protocol, $"%{pagination.Filter}%"));
            }
            await _httpContextAccessor.HttpContext!.InsertParameterPagination(queryable, pagination.RecordsNumber);
            var modelo = await queryable.OrderBy(x => x.Protocol).Paginate(pagination).ToListAsync();

            return new ActionResponse<IEnumerable<Study>>
            {
                WasSuccess = true,
                Result = queryable
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<IEnumerable<Study>>(ex);
        }
    }

    public async Task<ActionResponse<Study>> GetAsync(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return new ActionResponse<Study>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_InvalidId)]
                };
            }
            var modelo = await _context.Studies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.StudyId == id);
            if (modelo == null)
            {
                return new ActionResponse<Study>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_RegisterNotFound)]
                };
            }

            return new ActionResponse<Study>
            {
                WasSuccess = true,
                Result = modelo
            };
        }
        catch (Exception ex)
        {
            return await _httpErrorHandler.HandleErrorAsync<Study>(ex);
        }
    }

    public async Task<ActionResponse<Study>> UpdateAsync(Study modelo)
    {
        if (modelo == null || modelo.StudyId == Guid.Empty)
        {
            return new ActionResponse<Study>
            {
                WasSuccess = false,
                Message = _localizer[nameof(Resource.Generic_InvalidId)]
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            //Para guardar el dato del sponsor
            var DatoSponsor = await _context.Sponsors.AsNoTracking().FirstOrDefaultAsync(x => x.SponsorId == modelo.SponsorId);
            modelo.FullStudy = $"{modelo.Protocol} - {DatoSponsor!.Name}";

            Study NuevoModelo = _mapperService.Map<Study, Study>(modelo);
            _context.Studies.Update(NuevoModelo);

            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<Study>
            {
                WasSuccess = true,
                Result = modelo,
                Message = _localizer[nameof(Resource.Generic_Success)]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<Study>(ex);
        }
    }

    public async Task<ActionResponse<Study>> AddAsync(Study modelo, string username)
    {
        User user = await _userHelper.GetUserByUserNameAsync(username);
        if (user == null)
        {
            return new ActionResponse<Study>
            {
                WasSuccess = false,
                Message = _localizer[nameof(Resource.Generic_AuthIdFail)]
            };
        }
        //Para guardar el dato del sponsor
        var DatoSponsor = await _context.Sponsors.AsNoTracking().FirstOrDefaultAsync(x => x.SponsorId == modelo.SponsorId);
        modelo.FullStudy = $"{modelo.Protocol} - {DatoSponsor!.Name}";
        modelo.CorporationId = Convert.ToInt32(user.CorporationId);

        if (!ValidatorModel.IsValid(modelo, out var errores))
        {
            return new ActionResponse<Study>
            {
                WasSuccess = false,
                Message = _localizer[nameof(Resource.Generic_InvalidModel)]
            };
        }

        await _transactionManager.BeginTransactionAsync();
        try
        {
            Study NuevoModelo = _mapperService.Map<Study, Study>(modelo);
            NuevoModelo.StudyId = Guid.NewGuid();
            var idStudy = NuevoModelo.StudyId;
            var idCorp = NuevoModelo.CorporationId;
            var subId1 = Guid.NewGuid();
            var subId2 = Guid.NewGuid();
            var subId3 = Guid.NewGuid();
            var subId4 = Guid.NewGuid();
            var subId5 = Guid.NewGuid();
            var subId6 = Guid.NewGuid();
            var subId7 = Guid.NewGuid();
            var subId8 = Guid.NewGuid();
            var subId9 = Guid.NewGuid();
            var subId10 = Guid.NewGuid();
            var subId11 = Guid.NewGuid();
            var subId12 = Guid.NewGuid();
            var subId13 = Guid.NewGuid();
            var subId14 = Guid.NewGuid();
            var subId15 = Guid.NewGuid();
            var subId16 = Guid.NewGuid();
            var subId17 = Guid.NewGuid();
            var subId18 = Guid.NewGuid();
            var subId19 = Guid.NewGuid();
            var subId20 = Guid.NewGuid();
            var subId21 = Guid.NewGuid();
            var subId22 = Guid.NewGuid();
            var subId23 = Guid.NewGuid();
            var subId24 = Guid.NewGuid();
            var subId25 = Guid.NewGuid();
            var subId26 = Guid.NewGuid();
            var subId27 = Guid.NewGuid();
            var subId28 = Guid.NewGuid();
            var subId29 = Guid.NewGuid();
            var subId30 = Guid.NewGuid();
            var subId31 = Guid.NewGuid();
            var subId32 = Guid.NewGuid();
            var subId33 = Guid.NewGuid();
            var subId34 = Guid.NewGuid();
            var subId35 = Guid.NewGuid();
            var subId36 = Guid.NewGuid();
            var subId37 = Guid.NewGuid();
            var subId38 = Guid.NewGuid();
            var subId39 = Guid.NewGuid();
            var subId40 = Guid.NewGuid();
            var subId41 = Guid.NewGuid();
            var subId42 = Guid.NewGuid();
            var subId43 = Guid.NewGuid();
            var subId44 = Guid.NewGuid();
            var subId45 = Guid.NewGuid();
            var subId46 = Guid.NewGuid();
            var subId47 = Guid.NewGuid();
            var subId48 = Guid.NewGuid();
            var subId49 = Guid.NewGuid();
            var subId50 = Guid.NewGuid();

            NuevoModelo.EdocCategories = new List<EdocCategory>()
            {
                new EdocCategory  {Name = "Monitoring", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId6, Name = "Contact List", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId6) },
                        new EdocSubCategory { EdocSubCategoryId = subId7, Name = "Monitor Visit Letters", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId7) },
                        new EdocSubCategory { EdocSubCategoryId = subId8, Name = "Site Visit Log", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId8) },
                        new EdocSubCategory { EdocSubCategoryId = subId9, Name = "Site Contact Sheet", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId9) },
                        new EdocSubCategory { EdocSubCategoryId = subId10, Name = "Study Logs", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId10) }
                    }},
                new EdocCategory  {Name = "Delegation Log and Staff Training", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId11, Name = "Site Delegation Log", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId11) },
                        new EdocSubCategory { EdocSubCategoryId = subId12, Name = "Study-Specific Training Records", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId12) }
                    }},
                new EdocCategory  {Name = "Protocol/Amendments", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId13, Name = "Protocol Acnowledgement", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId13) },
                        new EdocSubCategory { EdocSubCategoryId = subId14, Name = "Protocol Clarification Letters", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId14) },
                        new EdocSubCategory { EdocSubCategoryId = subId15, Name = "Protocol Signature Pages", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId15) },
                        new EdocSubCategory { EdocSubCategoryId = subId16, Name = "Site Contact Sheet", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId16) },
                        new EdocSubCategory { EdocSubCategoryId = subId17, Name = "Protocol/Amendments", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId17) }
                    }},
                new EdocCategory  {Name = "Study Materials", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId18, Name = "Non-Drug Shipment Receipts/Records", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId18) },
                        new EdocSubCategory { EdocSubCategoryId = subId19, Name = "Reference Materials", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId19) },
                        new EdocSubCategory { EdocSubCategoryId = subId20, Name = "Inclusion/Exclusion Criteria", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId20) },
                        new EdocSubCategory { EdocSubCategoryId = subId21, Name = "CRF", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId21) },
                        new EdocSubCategory { EdocSubCategoryId = subId22, Name = "Source Documents", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId22) },
                        new EdocSubCategory { EdocSubCategoryId = subId23, Name = "Study Logs", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId23) },
                        new EdocSubCategory { EdocSubCategoryId = subId24, Name = "Study Manuals", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId24) },
                        new EdocSubCategory { EdocSubCategoryId = subId25, Name = "Subject Materials", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId25) }
                    }},
                new EdocCategory  {Name = "Pharmacy", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId26, Name = "Drug Accountability Log", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId26) },
                        new EdocSubCategory { EdocSubCategoryId = subId27, Name = "Drug/Device Receipts", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId27) },
                        new EdocSubCategory { EdocSubCategoryId = subId28, Name = "Non-Drug Supply Receipts/Records", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId28) },
                        new EdocSubCategory { EdocSubCategoryId = subId29, Name = "Supply Destruction Records", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId29) }
                    }},
                new EdocCategory  {Name = "Institutional Review Board (IRB)", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId30, Name = "Informed Consent Forms", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId30) },
                        new EdocSubCategory { EdocSubCategoryId = subId31, Name = "Notice of Approval/Reapproval", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId31) },
                        new EdocSubCategory { EdocSubCategoryId = subId32, Name = "IRB Submissions", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId32) },
                        new EdocSubCategory { EdocSubCategoryId = subId33, Name = "IRB Approvals", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId33) },
                        new EdocSubCategory { EdocSubCategoryId = subId34, Name = "IRB Recruitment Materials", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId34) },
                        new EdocSubCategory { EdocSubCategoryId = subId35, Name = "IRB Rosters", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId35) },
                        new EdocSubCategory { EdocSubCategoryId = subId36, Name = "IRB Correspondence", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId36) }
                    }},
                new EdocCategory  {Name = "SAEs/Deviations", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId37, Name = "Deviations", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId37) },
                        new EdocSubCategory { EdocSubCategoryId = subId38, Name = "SAE Reporting Forms", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId38) }
                    }},
                new EdocCategory  {Name = "Form FDA 1572/Statement of Investigator", StudyId = idStudy, CorporationId =idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId39, Name = "FDA 1572/Investigator Statement", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId39) }
                    }},
                new EdocCategory  {Name = "Financial Disclosure Forms", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId40, Name = "Financial Disclosure Forms", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId40) }
                    }},
                new EdocCategory  {Name = "Investigator Brochure/Safety Letters", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId41, Name = "IB/Package Insert", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId41) },
                        new EdocSubCategory { EdocSubCategoryId = subId42, Name = "Safety Letters", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId42) }
                    }},
                new EdocCategory  {Name = "Laboratory", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId43, Name = "Laboratory Documents/Manuals", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId43) },
                        new EdocSubCategory { EdocSubCategoryId = subId44, Name = "Packing Lists", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId44) }
                    }},
                new EdocCategory  {Name = "Communication", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId45, Name = "Discussion Minutes", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId45) },
                        new EdocSubCategory { EdocSubCategoryId = subId46, Name = "General Correspondence", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId46) },
                        new EdocSubCategory { EdocSubCategoryId = subId47, Name = "News Letters", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId47) },
                        new EdocSubCategory { EdocSubCategoryId = subId48, Name = "Notes-to-File", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId48) }
                    }},
                new EdocCategory  {Name = "Contracts and Budgets", StudyId = idStudy, CorporationId = idCorp,
                    EdocSubCategories = new List<EdocSubCategory>()
                    {
                        new EdocSubCategory { EdocSubCategoryId = subId49, Name = "Study Agreements", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId49) },
                        new EdocSubCategory { EdocSubCategoryId = subId50, Name = "Budget", StudyId = idStudy, CorporationId = idCorp, NameContainer = CreateContainer(subId50) }
                    }},
            };
            _context.Studies.Add(NuevoModelo);
            await _transactionManager.SaveChangesAsync();
            await _transactionManager.CommitTransactionAsync();

            return new ActionResponse<Study>
            {
                WasSuccess = true,
                Result = modelo,
                Message = _localizer[nameof(Resource.Generic_Success)]
            };
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();
            return await _httpErrorHandler.HandleErrorAsync<Study>(ex);
        }
    }

    private static string CreateContainer(Guid EdocSubCategoryId)
    {
        Guid idGenerado = EdocSubCategoryId;
        string idFormateado = idGenerado.ToString()
                                        .Replace("-", "")
                                        .Replace(" ", "")
                                        .ToLowerInvariant();

        Guid id = Guid.NewGuid();
        return $"subedoc{id.ToString().Replace("-", "").Replace(" ", "").ToLowerInvariant()}";
    }

    public async Task<ActionResponse<bool>> DeleteAsync(Guid id)
    {
        await _transactionManager.BeginTransactionAsync();
        try
        {
            var DataRemove = await _context.Studies.FindAsync(id);
            if (DataRemove == null)
            {
                return new ActionResponse<bool>
                {
                    WasSuccess = false,
                    Message = _localizer[nameof(Resource.Generic_IdNotFound)]
                };
            }

            _context.Studies.Remove(DataRemove);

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
            return await _httpErrorHandler.HandleErrorAsync<bool>(ex);
        }
    }
}