using Asp.Versioning;
using Azure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using Trialx.AppBack.Data;
using Trialx.AppBack.DependencyInjection;
using Trialx.AppBack.keyVaultReader;
using Trialx.AppBack.LoadCountries;
using Trialx.AppInfra;
using Trialx.Domain.Resources;
using Trialx.DomainLogic.ResponcesSec;
using Trialx.DomainLogic.ResponsesSec;
using AppUser = Trialx.Domain.Entities.User;

var builder = WebApplication.CreateBuilder(args);

//Estas lineas es para conectar y verificar si se esta trayendo los datos.....
//var vaultUri = "https://trialxappbackvault.vault.azure.net/";
//var credential = new AzureCliCredential(); // ? bypass directo
//var client = new SecretClient(new Uri(vaultUri), credential);
//var secret = await client.GetSecretAsync("SendGrid--SendGridApiKey");
//var secret2 = await client.GetSecretAsync("UrlFrontend");
//Console.WriteLine($"Valor del secreto: {secret.Value.Value}");

//Para Desarrollo
//var vaultUri = new Uri("https://trialxappbackvault.vault.azure.net/");
//builder.Configuration.AddAzureKeyVault(vaultUri, new AzureCliCredential());

//Para Produccion
var vaultUri = new Uri("https://trialxappbackvault.vault.azure.net/");
builder.Configuration.AddAzureKeyVault(vaultUri, new DefaultAzureCredential());

try
{
    //Localización
    builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
    builder.Services.AddSingleton<IStringLocalizerFactory, ResourceManagerStringLocalizerFactory>();
    builder.Services.AddSingleton(typeof(IStringLocalizer<>), typeof(StringLocalizer<>));
    builder.Services.AddSingleton<IStringLocalizer>(sp =>
    {
        var factory = sp.GetRequiredService<IStringLocalizerFactory>();
        return factory.Create("Resource", typeof(Resource).Assembly.GetName().Name!);
    });

    builder.Services.Configure<RequestLocalizationOptions>(options =>
    {
        var cultures = new[] { "es", "en" }.Select(c => new CultureInfo(c)).ToList();
        options.DefaultRequestCulture = new RequestCulture("en");
        options.SupportedCultures = cultures;
        options.SupportedUICultures = cultures;
        options.RequestCultureProviders = new List<IRequestCultureProvider>
        {
            new QueryStringRequestCultureProvider(),
            new AcceptLanguageHeaderRequestCultureProvider(),
            new CookieRequestCultureProvider()
        };
    });

    //Base de datos
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString))
        throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está definida.");

    builder.Services.AddDbContext<DataContext>(x =>
        x.UseSqlServer(connectionString, option => option.MigrationsAssembly("Trialx.AppBack")));

    //Identity
    builder.Services.AddIdentity<AppUser, IdentityRole>(cfg =>
    {
        cfg.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
        cfg.SignIn.RequireConfirmedEmail = true;
        cfg.User.RequireUniqueEmail = false;
        cfg.Password.RequireDigit = false;
        cfg.Password.RequiredUniqueChars = 0;
        cfg.Password.RequireLowercase = false;
        cfg.Password.RequireNonAlphanumeric = false;
        cfg.Password.RequireUppercase = false;
        cfg.Lockout.MaxFailedAccessAttempts = 3;
        cfg.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        cfg.Lockout.AllowedForNewUsers = true;
    }).AddDefaultTokenProviders()
      .AddEntityFrameworkStores<DataContext>();

    //JWT
    var jwtKey = builder.Configuration["jwtKey"];
    if (string.IsNullOrEmpty(jwtKey))
        throw new InvalidOperationException("'jwtKey' no está definido en la configuración.");

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddCookie()
        .AddJwtBearer(x => x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        });

    //Para Manejo Generico de KeyVault en Modelos o Llaves directamente
    builder.Services.AddSingleton<KeyVaultReader>();

    //Configuración de secciones
    builder.Services.Configure<SendGridSettings>(builder.Configuration.GetSection("SendGrid"));
    builder.Services.Configure<SendSmsSetting>(builder.Configuration.GetSection("SendSms"));
    builder.Services.Configure<AdobeSetting>(builder.Configuration.GetSection("Adobekey"));
    builder.Services.Configure<ImgSetting>(builder.Configuration.GetSection("ImgSoftware"));
    builder.Services.Configure<AzureSetting>(builder.Configuration.GetSection("ConnectionStrings"));
    builder.Services.Configure<JwtKeySetting>(options => options.jwtKey = jwtKey);

    //Infraestructura
    builder.Services.AddControllers()
        .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
    builder.Services.AddOpenApi();
    builder.Services.AddApiVersioning(options =>
    {
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.ReportApiVersions = true;
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
    }).AddMvc().AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

    builder.Services.AddTransient<SeedDb>();
    builder.Services.AddScoped<IApiService, ApiService>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddMemoryCache();
    InfraRegistration.AddInfraRegistration(builder.Services, builder.Configuration);
    UnitOfWorkRegistration.AddUnitOfWorkRegistration(builder.Services);

    //CORS
    var UriFront = builder.Configuration["UrlFrontend"];
    var UriLocalHost = builder.Configuration["UrlLocalhost"];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowSpecificOrigin", builder =>
        {
            builder.WithOrigins($"{UriLocalHost}", $"{UriFront}")
                   .AllowAnyHeader()
                   .AllowAnyMethod()
                   .WithExposedHeaders(new[] { "Totalpages", "Counting" });
        });
    });

    //Construcción y arranque
    var app = builder.Build();

    var localizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
    app.UseRequestLocalization(localizationOptions);

    //Seeder con manejo de errores
    try
    {
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<SeedDb>();
        await seeder.SeedAsync();
        Console.WriteLine("Seeder ejecutado correctamente");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en Seeder: {ex.Message}");
    }

    app.UseCors("AllowSpecificOrigin");
    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    Console.WriteLine(" App corriendo...");
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($" Error crítico en Program.cs: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
    throw;
}