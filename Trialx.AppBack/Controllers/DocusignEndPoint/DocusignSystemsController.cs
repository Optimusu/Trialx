using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Trialx.AppBack.DocusignServices;
using Trialx.AppBack.DocusignServices.SecuritySign;
using Trialx.AppBack.Helper;
using Trialx.AppInfra;
using Trialx.AppInfra.FileHelper;
using Trialx.AppInfra.Transactions;
using Trialx.AppInfra.UserHelper;
using Trialx.Domain.Entities;
using Trialx.DomainLogic.DocusignDTO;
using Trialx.DomainLogic.ResponcesSec;

namespace Trialx.AppBack.Controllers.DocusignEndPoint;

[ApiController]
[ApiVersion("1.0")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/v{version:apiVersion}/docusign")]
public class DocusignSystemsController : ControllerBase
{
    private readonly DataContext _context;
    private readonly ITransactionManager _transactionManager;
    private readonly IDocuSignInfraService _docuSignService;
    private readonly IFileStorage _fileStorage;
    private readonly IMemoryCache _cache;
    private readonly IStringLocalizer _localizer;
    private readonly IPdfMergeService _pdfMergeService;
    private readonly IUserHelper _userHelper;

    public DocusignSystemsController(DataContext context, ITransactionManager transactionManager,
        IDocuSignAuthService authService, IDocuSignInfraService docuSignService,
        IFileStorage fileStorage, IMemoryCache cache, IStringLocalizer localizer,
        IPdfMergeService pdfMergeService, IUserHelper userHelper)
    {
        _context = context;
        _transactionManager = transactionManager;
        _docuSignService = docuSignService;
        _fileStorage = fileStorage;
        _cache = cache;
        _localizer = localizer;
        _pdfMergeService = pdfMergeService;
        _userHelper = userHelper;
    }

    [HttpGet("lista")]
    public async Task<IActionResult> GetLIst()
    {
        var ListCountry = await _context.States.Where(x => x.CountryId == 1).ToListAsync();
        return Ok(ListCountry);
    }

    [HttpGet("start-signing")]
    public async Task<ActionResult<SigningResponse>> StartSigning([FromQuery] Guid edocStudyId)
    {
        ClaimsDTOs userClaimsInfo = User.GetEmailOrThrow(_localizer, HttpContext);
        Guid userId = Guid.Parse(userClaimsInfo.Id);
        var signingId = Guid.NewGuid();

        if (userClaimsInfo.Role == "Administrator")
            return BadRequest("Administrators cannot sign documents");

        var edocData = await _context.EdocStudies
            .AsNoTracking()
            .Include(e => e.EdocSubCategory)
            .Where(e => e.EdocStudyId == edocStudyId)
            .FirstOrDefaultAsync();

        if (edocData == null)
            return NotFound("Study not found");

        var edocContainer = edocData.EdocSubCategory?.NameContainer;
        var result = await _fileStorage.GetFileBase64Async(edocData.File!, edocContainer!);
        var fileBase64 = result?.Base64;
        string? mimeType = null;

        if (!string.IsNullOrEmpty(fileBase64))
        {
            var commaIndex = fileBase64.IndexOf(',');
            if (commaIndex >= 0)
            {
                var header = fileBase64.Substring(0, commaIndex);
                var mimeStart = header.IndexOf(':') + 1;
                var mimeEnd = header.IndexOf(';');
                if (mimeStart >= 0 && mimeEnd > mimeStart)
                    mimeType = header.Substring(mimeStart, mimeEnd - mimeStart);

                fileBase64 = fileBase64.Substring(commaIndex + 1)
                                       .Replace("\n", "")
                                       .Replace("\r", "")
                                       .Trim();
            }
        }

        var fileName = edocData.FileNameOriginal;

        if (string.IsNullOrEmpty(fileBase64))
            return BadRequest("Archivo no disponible");

        var accessToken = await _docuSignService.ExchangeTokenAsync(); // JWT Grant
        var envelopeId = await _docuSignService.CreateEnvelopeAsync(accessToken, fileBase64, fileName!);
        var signingUrl = await _docuSignService.GenerateRecipientViewUrlAsync(accessToken, envelopeId, "firmante@example.com", "Firmante", signingId.ToString());

        var signingData = new SigningData
        {
            FileBase64 = fileBase64,
            File = edocData.File!,
            FileName = fileName!,
            EdocContainer = edocContainer!,
            MimeType = mimeType!,
            EdocStudyId = edocStudyId,
            Timestamp = DateTime.UtcNow,
            UserId = userId,
            AccessToken = accessToken,
            EnvelopeId = envelopeId
        };

        _cache.Set($"signing:{signingId}", signingData, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        });

        return Ok(new SigningResponse
        {
            SigningUrl = signingUrl,
            State = signingId
        });
    }

    [HttpGet("finish-signing")]
    [AllowAnonymous]
    public async Task<IActionResult> FinishSigning([FromQuery] string state)
    {
        var signingId = Guid.Parse(state);

        if (!_cache.TryGetValue($"signing:{signingId}", out SigningData? signingData))
            return BadRequest("Sesión no encontrada");

        var accessToken = signingData!.AccessToken;
        var envelopeId = signingData.EnvelopeId;

        if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(envelopeId))
            return BadRequest("Datos incompletos para procesar la firma");

        if (string.IsNullOrEmpty(signingData.File) || string.IsNullOrEmpty(signingData.EdocContainer) || string.IsNullOrEmpty(signingData.FileName))
            return BadRequest("Datos de archivo incompletos");

        try
        {
            var signedDocument = await _docuSignService.GetSignedDocumentAsync(accessToken!, envelopeId!);
            var certificate = await _docuSignService.GetCertificateOfCompletionAsync(accessToken!, envelopeId!);

            // Solo tomar página 1 del certificado y se agregara al final del documento firmado
            var trimmedCertificate = _pdfMergeService.ExtractPages(certificate, 1);
            // O si querés página 1 y 3:

            //Para unir el signedDocument y el certificate en un solo PDF
            var mergedDocument = _pdfMergeService.MergeDocuments(signedDocument, trimmedCertificate);

            await _transactionManager.BeginTransactionAsync();

            Guid idUser = signingData.UserId!.Value;
            Guid idEdocStudy = signingData.EdocStudyId;
            User user = await _userHelper.GetUserByIdAsync(idUser);
            var Usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == user.Email && u.UserName == user.UserName);
            var updateSigner = await _context.EdocSigners
                .Where(es => es.EdocStudyId == signingData.EdocStudyId && es.UsuarioId == Usuario!.UsuarioId)
                .FirstOrDefaultAsync();
            updateSigner!.Signated = true;
            updateSigner.DateSigned = DateTime.UtcNow;
            _context.EdocSigners.Update(updateSigner);
            await _context.SaveChangesAsync();

            // Guardar en Azure, disco, o base de datos
            await _fileStorage.SaveFileAsync(mergedDocument, signingData!.File, signingData.EdocContainer!, signingData.FileName!, signingData.MimeType);

            await _transactionManager.CommitTransactionAsync();
            _cache.Remove($"signing:{signingId}");

            // Redirigir al frontend con éxito
            return Content(@"
                        <html>
                          <head>
                            <script>
                              if (window.top !== window.self) {
                                window.top.location = 'https://trialxappfront-bucwhcf9eefucncx.canadacentral-01.azurewebsites.net/firma-exitosa';
                              } else {
                                window.location = 'https://trialxappfront-bucwhcf9eefucncx.canadacentral-01.azurewebsites.net/firma-exitosa';
                              }
                            </script>
                          </head>
                          <body>
                            Redirigiendo...
                          </body>
                        </html>", "text/html");
        }
        catch (Exception ex)
        {
            await _transactionManager.RollbackTransactionAsync();

            return Content(@"
                        <html>
                          <head>
                            <script>
                              if (window.top !== window.self) {
                                window.top.location = 'https://trialxappfront-bucwhcf9eefucncx.canadacentral-01.azurewebsites.net/firma-error';
                              } else {
                                window.location = 'https://trialxappfront-bucwhcf9eefucncx.canadacentral-01.azurewebsites.net/firma-error';
                              }
                            </script>
                          </head>
                          <body>
                            Redirigiendo...
                          </body>
                        </html>", "text/html");
        }
    }
}