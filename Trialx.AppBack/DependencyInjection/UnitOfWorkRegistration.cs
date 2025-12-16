using Spix.Services.ImplementEntties;
using Trial.Services.ImplementStudy;
using Trial.Services.InterfacesStudy;
using Trial.UnitOfWork.ImplementStudy;
using Trialx.Services.ImplementGen;
using Trialx.Services.ImplementSecure;
using Trialx.Services.ImplementStudy;
using Trialx.Services.InterfaceEntities;
using Trialx.Services.InterfacesGen;
using Trialx.Services.InterfacesGeneralPoints;
using Trialx.Services.InterfacesSecure;
using Trialx.Services.InterfacesStudy;
using Trialx.UnitOfWork.ImplementEntities;
using Trialx.UnitOfWork.ImplementGen;
using Trialx.UnitOfWork.ImplementGeneralPoints;
using Trialx.UnitOfWork.ImplementSecure;
using Trialx.UnitOfWork.ImplementStudy;
using Trialx.UnitOfWork.InterfaceEntities;
using Trialx.UnitOfWork.InterfacesGen;
using Trialx.UnitOfWork.InterfacesGeneralPoints;
using Trialx.UnitOfWork.InterfacesSecure;
using Trialx.UnitOfWork.InterfacesStudy;

namespace Trialx.AppBack.DependencyInjection;

public class UnitOfWorkRegistration
{
    public static void AddUnitOfWorkRegistration(IServiceCollection services)
    {
        //GeneralPoint
        services.AddScoped<IGeneralPointUnitOfWork, GeneralPointUnitOfWork>();
        services.AddScoped<IGeneralPointService, GeneralPointService>();

        //EntitiesSecurities Software
        services.AddScoped<IAccountUnitOfWork, AccountUnitOfWork>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUsuarioUnitOfWork, UsuarioUnitOfWork>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IUsuarioRoleUnitOfWork, UsuarioRoleUnitOfWork>();
        services.AddScoped<IUsuarioRoleService, UsuarioRoleService>();

        //Entities
        services.AddScoped<ICountryUnitOfWork, CountryUnitOfWork>();
        services.AddScoped<ICountryServices, CountryService>();
        services.AddScoped<IStateUnitOfWork, StateUnitOfWork>();
        services.AddScoped<IStateService, StateService>();
        services.AddScoped<ICityUnitOfWork, CityUnitOfWork>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ISoftPlanUnitOfWork, SoftPlanUnitOfWork>();
        services.AddScoped<ISoftPlanService, SoftPlanService>();
        services.AddScoped<ICorporationUnitOfWork, CorporationUnitOfWork>();
        services.AddScoped<ICorporationService, CorporationService>();
        services.AddScoped<IManagerUnitOfWork, ManagerUnitOfWork>();
        services.AddScoped<IManagerService, ManagerService>();

        //EntitiesGen
        services.AddScoped<IDocumentTypeUnitOfWork, DocumentTypeUnitOfWork>();
        services.AddScoped<IDocumentTypeService, DocumentTypeService>();
        services.AddScoped<ITherapeuticAreaUnitOfWork, TherapeuticAreaUnitOfWork>();
        services.AddScoped<ITherapeuticAreaService, TherapeuticAreaService>();
        services.AddScoped<IIndicationUnitOfWork, IndicationUnitOfWork>();
        services.AddScoped<IIndicationService, IndicationService>();
        services.AddScoped<ISponsorUnitOfWork, SponsorUnitOfWork>();
        services.AddScoped<ISponsorService, SponsorService>();
        services.AddScoped<IEnrollingUnitOfWork, EnrollingUnitOfWork>();
        services.AddScoped<IEnrollingService, EnrollingService>();
        services.AddScoped<IIrbUnitOfWork, IrbUnitOfWork>();
        services.AddScoped<IIrbService, IrbService>();
        services.AddScoped<ICroUnitOfWork, CroUnitOfWork>();
        services.AddScoped<ICroService, CroService>();

        //EntitiesStudies
        services.AddScoped<IStudyUnitOfWork, StudyUnitOfWork>();
        services.AddScoped<IStudyService, StudyService>();
        services.AddScoped<IEdocCatetoryUnitOfWork, EdocCatetoryUnitOfWork>();
        services.AddScoped<IEdocCatetoryService, EdocCatetoryService>();
        services.AddScoped<IEdocSubCatetoryUnitOfWork, EdocSubCatetoryUnitOfWork>();
        services.AddScoped<IEdocSubCatetoryService, EdocSubCategoryService>();
        services.AddScoped<IEdocStudyUnitOfWork, EdocStudyUnitOfWork>();
        services.AddScoped<IEdocStudyService, EdocStudyService>();
        services.AddScoped<IEdocSignerUnitOfWork, EdocSignerUnitOfWork>();
        services.AddScoped<IEdocSignerService, EdocSignerService>();
    }
}