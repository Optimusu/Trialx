namespace Trialx.AppInfra.FileHelper;

public interface IPdfConverter
{
    Task<byte[]> ConvertDocxToPdfAsync(byte[] docxBytes);

    Task<byte[]> ConvertPptxToPdfAsync(byte[] pptxBytes);

    Task<byte[]> ConvertImageToPdfAsync(byte[] imageBytes, string mimeType);
}