using Trialx.Domain.EntitiesSoft;

namespace Trialx.AppInfra.FileHelper;

public interface IConsentPdfService
{
    byte[] AddSignatureToConsentPdf(byte[] pdfBytes, string signatureBase64, string language);

    byte[] GenerateConsentPdf(byte[] templateBytes, Patient data, string language);
}