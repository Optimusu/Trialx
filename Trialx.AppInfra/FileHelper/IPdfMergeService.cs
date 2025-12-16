namespace Trialx.AppInfra.FileHelper;

public interface IPdfMergeService
{
    byte[] ExtractPages(byte[] pdfBytes, params int[] pageNumbers);

    byte[] MergeDocuments(byte[] mainDocument, byte[] certificateDocument);
}