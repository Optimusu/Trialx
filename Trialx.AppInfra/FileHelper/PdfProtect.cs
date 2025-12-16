using Adobe.PDFServicesSDK;
using Adobe.PDFServicesSDK.auth;
using Adobe.PDFServicesSDK.exception;
using Adobe.PDFServicesSDK.io;
using Adobe.PDFServicesSDK.pdfjobs.jobs;
using Adobe.PDFServicesSDK.pdfjobs.parameters.protectpdf;
using Adobe.PDFServicesSDK.pdfjobs.parameters.removeprotection;
using Adobe.PDFServicesSDK.pdfjobs.results;
using Microsoft.Extensions.Options;
using Trialx.DomainLogic.ResponsesSec;

namespace Trialx.AppInfra.FileHelper;

public class PdfProtect : IPdfProtect
{
    private readonly AdobeSetting _adobeOption;

    public PdfProtect(IOptions<AdobeSetting> adobeOption)
    {
        _adobeOption = adobeOption.Value;
    }

    public async Task<byte[]> ApplyProtectionAsync(byte[] inputPdf)
    {
        try
        {
            ICredentials credentials = new ServicePrincipalCredentials(
               _adobeOption.client_id,
               _adobeOption.client_secret);

            // Creates a PDF Services instance
            PDFServices pdfServices = new PDFServices(credentials);

            // Subís el PDF como asset
            using var inputStream = new MemoryStream(inputPdf);
            IAsset inputAsset = pdfServices.Upload(inputStream, PDFServicesMediaType.PDF.GetMIMETypeValue());

            // Definís los parámetros de protección
            var protectParams = ProtectPDFParams.PasswordProtectParamsBuilder()
                .SetOwnerPassword("clave-secreta")
                .SetEncryptionAlgorithm(EncryptionAlgorithm.AES_256)
                .SetContentEncryption(ContentEncryption.ALL_CONTENT_EXCEPT_METADATA)
                .Build();

            // Creás y ejecutás el job
            var job = new ProtectPDFJob(inputAsset, protectParams);
            string location = pdfServices.Submit(job);
            var response = pdfServices.GetJobResult<ProtectPDFResult>(location, typeof(ProtectPDFResult));

            // Descargás el resultado
            IAsset resultAsset = response.Result.Asset;
            StreamAsset streamAsset = pdfServices.GetContent(resultAsset);

            using var outputStream = new MemoryStream();
            await streamAsset.Stream.CopyToAsync(outputStream);
            return outputStream.ToArray();
        }
        catch (ServiceApiException ex)
        {
            Console.WriteLine($"[AdobeAPIError] Status: {ex.StatusCode}, Message: {ex.Message}");
            throw new InvalidOperationException("Error en la API de Adobe PDF Services", ex);
        }
        catch (ServiceUsageException ex)
        {
            Console.WriteLine($"[AdobeUsageError] Message: {ex.Message}");
            throw new InvalidOperationException("Error de uso del servicio Adobe PDF", ex);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[IOError] Message: {ex.Message}");
            throw new InvalidOperationException("Error de lectura/escritura de stream", ex);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UnhandledError] {ex.GetType().Name}: {ex.Message}");
            throw;
        }
    }

    public async Task<byte[]> RemoveProtectionAsync(byte[] protectedPdf)
    {
        try
        {
            ICredentials credentials = new ServicePrincipalCredentials(
        _adobeOption.client_id,
        _adobeOption.client_secret
    );

            PDFServices pdfServices = new PDFServices(credentials);

            using var inputStream = new MemoryStream(protectedPdf);
            IAsset inputAsset = pdfServices.Upload(inputStream, PDFServicesMediaType.PDF.GetMIMETypeValue());

            var removeParams = new RemoveProtectionParams("clave-secreta");
            var job = new RemoveProtectionJob(inputAsset, removeParams);

            string location = pdfServices.Submit(job);
            var response = pdfServices.GetJobResult<RemoveProtectionResult>(location, typeof(RemoveProtectionResult));

            IAsset resultAsset = response.Result.Asset;
            StreamAsset streamAsset = pdfServices.GetContent(resultAsset);

            using var outputStream = new MemoryStream();
            await streamAsset.Stream.CopyToAsync(outputStream);
            return outputStream.ToArray();
        }
        catch (ServiceApiException ex)
        {
            Console.WriteLine($"[AdobeAPIError] Status: {ex.StatusCode}, Message: {ex.Message}");
            throw new InvalidOperationException("Error en la API de Adobe PDF Services", ex);
        }
        catch (ServiceUsageException ex)
        {
            Console.WriteLine($"[AdobeUsageError] Message: {ex.Message}");
            throw new InvalidOperationException("Error de uso del servicio Adobe PDF", ex);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[IOError] Message: {ex.Message}");
            throw new InvalidOperationException("Error de lectura/escritura de stream", ex);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UnhandledError] {ex.GetType().Name}: {ex.Message}");
            throw;
        }
    }
}