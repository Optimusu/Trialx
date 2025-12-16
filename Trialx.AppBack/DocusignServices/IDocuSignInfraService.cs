namespace Trialx.AppBack.DocusignServices
{
    public interface IDocuSignInfraService
    {
        //Task<string> ExchangeTokenAsync(string code, string codeVerifier);

        Task<string> ExchangeTokenAsync();

        Task<string> CreateEnvelopeAsync(string accessToken, string fileBase64, string fileName);

        Task<string> GenerateRecipientViewUrlAsync(string accessToken, string envelopeId, string recipientEmail, string recipientName, string state);

        Task<byte[]> GetSignedDocumentAsync(string accessToken, string envelopeId);

        Task<byte[]> GetCertificateOfCompletionAsync(string accessToken, string envelopeId);
    }
}