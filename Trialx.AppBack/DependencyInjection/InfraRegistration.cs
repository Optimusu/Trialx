using Mapster;
using MapsterMapper;
using Trialx.AppBack.DocusignServices;
using Trialx.AppBack.DocusignServices.SecuritySign;
using Trialx.AppInfra.AuditTrail;
using Trialx.AppInfra.EmailHelper;
using Trialx.AppInfra.ErrorHandling;
using Trialx.AppInfra.FileHelper;
using Trialx.AppInfra.Mappings;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.AppInfra.UtilityTools;

namespace Trialx.AppBack.DependencyInjection;

public class InfraRegistration
{
    public static void AddInfraRegistration(IServiceCollection services, IConfiguration config)
    {
        // Manejo de Errores
        services.AddScoped<HttpErrorHandler>();

        // Manejo de transacciones por request
        services.AddScoped<IAuditTrailService, AuditTrailService>();

        // Servicio de autenticación con DocuSign
        services.AddScoped<IDocuSignAuthService, DocuSignAuthService>();
        services.AddScoped<IDocuSignInfraService, DocuSignInfraService>();
        services.AddTransient<JwtTokenGenerator>();
        services.AddScoped<IPdfMergeService, PdfMergeService>();
        services.AddScoped<IPdfProtect, PdfProtect>();
        services.AddScoped<IPdfConverter, PdfConverter>();
        services.AddHttpClient();

        // Manejo de transacciones por request
        services.AddScoped<ITransactionManager, TransactionManager>();

        // Utilidades para manejo de Imagenes o Archivos
        services.AddScoped<IFileStorage, FileStorage>();

        // Utilidades para autenticación y gestión de usuarios
        services.AddScoped<IUserHelper, UserHelper>();

        // Herramientas generales sin estado
        services.AddTransient<IUtilityTools, UtilityTools>();

        // Servicio de envío de correos
        services.AddTransient<IEmailHelper, EmailHelper>();

        // Configuración y mapeo con Mapster
        MapsterConfig.RegisterMappings();
        services.AddSingleton(TypeAdapterConfig.GlobalSettings);
        services.AddScoped<IMapper, ServiceMapper>();
        services.AddScoped<IMapperService, MapperService>();
    }
}