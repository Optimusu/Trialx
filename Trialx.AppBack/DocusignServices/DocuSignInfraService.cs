using System.Net.Http.Headers;
using System.Text;
using Trialx.AppBack.DocusignServices.SecuritySign;
using Trialx.AppBack.keyVaultReader;
using Trialx.DomainLogic.ResponcesSec;

namespace Trialx.AppBack.DocusignServices
{
    public class DocuSignInfraService : IDocuSignInfraService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly DocuSignSettings _settings;

        public DocuSignInfraService(IHttpClientFactory httpClientFactory,
            JwtTokenGenerator jwtTokenGenerator, KeyVaultReader kv)
        {
            _httpClientFactory = httpClientFactory;
            _settings = kv.GetSectionAsAsync<DocuSignSettings>("DocuSign").GetAwaiter().GetResult();
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<string> ExchangeTokenAsync()
        {
            return await _jwtTokenGenerator.GetAccessTokenAsync(_settings);
        }

        public async Task<string> CreateEnvelopeAsync(string accessToken, string fileBase64, string fileName)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var envelope = new
            {
                emailSubject = "Please sign this document",
                documents = new[]
                {
                new {
                    documentBase64 = fileBase64,
                    name = fileName,
                    fileExtension = "pdf",
                    documentId = "1"
                }
            },
                recipients = new
                {
                    signers = new[] {
                    new {
                        email = "firmante@example.com", // ← reemplazar dinámicamente
                        name = "Firmante",
                        recipientId = "1",
                        clientUserId = "123" // ← requerido para firma embebida
                    }
                }
                },
                status = "sent"
            };

            var json = System.Text.Json.JsonSerializer.Serialize(envelope);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_settings.ApiBaseUrl}/v2.1/accounts/{_settings.AccountId}/envelopes", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Envelope creation failed:");
                Console.WriteLine("Status: " + response.StatusCode);
                Console.WriteLine("Body: " + responseBody);
                throw new Exception("CreateEnvelope failed: " + responseBody);
            }

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            var envelopeId = System.Text.Json.JsonDocument.Parse(result).RootElement.GetProperty("envelopeId").GetString();
            return envelopeId!;
        }

        public async Task<string> GenerateRecipientViewUrlAsync(string accessToken, string envelopeId, string recipientEmail, string recipientName, string state)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            var signingId = Guid.Parse(state);
            var returnUrl = $"{_settings.ReturnUrl}{signingId}";
            var viewRequest = new
            {
                returnUrl = returnUrl,
                authenticationMethod = "none",
                email = recipientEmail,
                userName = recipientName,
                clientUserId = "123"
            };

            var json = System.Text.Json.JsonSerializer.Serialize(viewRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_settings.ApiBaseUrl}/v2.1/accounts/{_settings.AccountId}/envelopes/{envelopeId}/views/recipient", content);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            var url = System.Text.Json.JsonDocument.Parse(result).RootElement.GetProperty("url").GetString();
            return url!;
        }

        public async Task<byte[]> GetSignedDocumentAsync(string accessToken, string envelopeId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync($"{_settings.ApiBaseUrl}/v2.1/accounts/{_settings.AccountId}/envelopes/{envelopeId}/documents/1");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> GetCertificateOfCompletionAsync(string accessToken, string envelopeId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync($"{_settings.ApiBaseUrl}/v2.1/accounts/{_settings.AccountId}/envelopes/{envelopeId}/documents/certificate");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}