namespace Trialx.AppInfra.FileHelper;

public class PdfMergeService : IPdfMergeService
{
    public byte[] MergeDocuments(byte[] mainDocument, byte[] certificateDocument)
    {
        using var outputStream = new MemoryStream();
        using var doc = PdfSharpCore.Pdf.IO.PdfReader.Open(new MemoryStream(mainDocument), PdfSharpCore.Pdf.IO.PdfDocumentOpenMode.Import);
        using var cert = PdfSharpCore.Pdf.IO.PdfReader.Open(new MemoryStream(certificateDocument), PdfSharpCore.Pdf.IO.PdfDocumentOpenMode.Import);
        var outDoc = new PdfSharpCore.Pdf.PdfDocument();

        foreach (var page in doc.Pages)
            outDoc.AddPage(page);

        foreach (var page in cert.Pages)
            outDoc.AddPage(page);

        outDoc.Save(outputStream);
        return outputStream.ToArray();
    }

    public byte[] ExtractPages(byte[] pdfBytes, params int[] pageNumbers)
    {
        using var inputStream = new MemoryStream(pdfBytes);
        var inputDoc = PdfSharpCore.Pdf.IO.PdfReader.Open(inputStream, PdfSharpCore.Pdf.IO.PdfDocumentOpenMode.Import);
        var outputDoc = new PdfSharpCore.Pdf.PdfDocument();

        foreach (var pageIndex in pageNumbers)
        {
            if (pageIndex >= 1 && pageIndex <= inputDoc.PageCount)
                outputDoc.AddPage(inputDoc.Pages[pageIndex - 1]); // PdfSharp is 0-based
        }

        using var outputStream = new MemoryStream();
        outputDoc.Save(outputStream);
        return outputStream.ToArray();
    }
}