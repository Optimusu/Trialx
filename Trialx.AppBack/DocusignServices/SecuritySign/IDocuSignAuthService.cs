namespace Trialx.AppBack.DocusignServices.SecuritySign;

public interface IDocuSignAuthService
{
    string CodeVerifier { get; }

    string BuildAuthorizationUrl(string clientId, string redirectUri, string signingId, string codeVerifier);

    string GenerateCodeChallenge(string codeVerifier);

    string GenerateCodeVerifier();
}