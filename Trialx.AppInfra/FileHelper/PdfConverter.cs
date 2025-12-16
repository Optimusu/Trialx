using Adobe.PDFServicesSDK;
using Adobe.PDFServicesSDK.auth;
using Adobe.PDFServicesSDK.io;
using Adobe.PDFServicesSDK.pdfjobs.jobs;
using Adobe.PDFServicesSDK.pdfjobs.results;
using Microsoft.Extensions.Options;
using Trialx.DomainLogic.ResponsesSec;

namespace Trialx.AppInfra.FileHelper;

public class PdfConverter : IPdfConverter
{
    private readonly AdobeSetting _config;

    public PdfConverter(IOptions<AdobeSetting> config)
    {
        _config = config.Value;
    }

    private PDFServices CreatePdfServices()
    {
        var credentials = new ServicePrincipalCredentials(_config.client_id, _config.client_secret);
        return new PDFServices(credentials);
    }

    public async Task<byte[]> ConvertDocxToPdfAsync(byte[] docxBytes)
    {
        var pdfServices = CreatePdfServices();

        using var inputStream = new MemoryStream(docxBytes);
        IAsset inputAsset = pdfServices.Upload(inputStream, PDFServicesMediaType.DOCX.GetMIMETypeValue());

        var job = new CreatePDFJob(inputAsset);
        string location = pdfServices.Submit(job);
        var response = pdfServices.GetJobResult<CreatePDFResult>(location, typeof(CreatePDFResult));

        IAsset resultAsset = response.Result.Asset;
        StreamAsset streamAsset = pdfServices.GetContent(resultAsset);

        using var outputStream = new MemoryStream();
        await streamAsset.Stream.CopyToAsync(outputStream);
        return outputStream.ToArray();
    }

    public async Task<byte[]> ConvertPptxToPdfAsync(byte[] pptxBytes)
    {
        var pdfServices = CreatePdfServices();

        using var inputStream = new MemoryStream(pptxBytes);
        IAsset inputAsset = pdfServices.Upload(inputStream, PDFServicesMediaType.PPTX.GetMIMETypeValue());

        var job = new CreatePDFJob(inputAsset);
        string location = pdfServices.Submit(job);
        var response = pdfServices.GetJobResult<CreatePDFResult>(location, typeof(CreatePDFResult));

        IAsset resultAsset = response.Result.Asset;
        StreamAsset streamAsset = pdfServices.GetContent(resultAsset);

        using var outputStream = new MemoryStream();
        await streamAsset.Stream.CopyToAsync(outputStream);
        return outputStream.ToArray();
    }

    public async Task<byte[]> ConvertImageToPdfAsync(byte[] imageBytes, string mimeType)
    {
        var pdfServices = CreatePdfServices();

        var mediaType = mimeType switch
        {
            "image/jpeg" => PDFServicesMediaType.JPEG,
            "image/png" => PDFServicesMediaType.PNG,
            _ => throw new NotSupportedException($"Formato de imagen no soportado: {mimeType}")
        };

        using var inputStream = new MemoryStream(imageBytes);
        IAsset inputAsset = pdfServices.Upload(inputStream, mediaType.GetMIMETypeValue());

        var job = new CreatePDFJob(inputAsset);
        string location = pdfServices.Submit(job);
        var response = pdfServices.GetJobResult<CreatePDFResult>(location, typeof(CreatePDFResult));

        IAsset resultAsset = response.Result.Asset;
        StreamAsset streamAsset = pdfServices.GetContent(resultAsset);

        using var outputStream = new MemoryStream();
        await streamAsset.Stream.CopyToAsync(outputStream);
        return outputStream.ToArray();
    }
}