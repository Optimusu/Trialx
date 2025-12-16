using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Trialx.AppBack.DocusignServices.SecuritySign;

public class DocuSignAuthService : IDocuSignAuthService
{
    public string CodeVerifier { get; private set; } = null!;

    public string GenerateCodeVerifier()
    {
        var rng = RandomNumberGenerator.Create();
        var bytes = new byte[32];
        rng.GetBytes(bytes);
        CodeVerifier = Base64UrlEncode(bytes);
        return CodeVerifier;
    }

    public string GenerateCodeChallenge(string codeVerifier)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(codeVerifier));
        return Base64UrlEncode(bytes);
    }

    public string BuildAuthorizationUrl(string clientId, string redirectUri, string signingId, string CodeVerifier)
    {
        var codeChallenge = GenerateCodeChallenge(CodeVerifier);

        return $"https://account-d.docusign.com/oauth/auth" +
               $"?response_type=code" +
               $"&scope=signature" +
               $"&client_id={WebUtility.UrlEncode(clientId)}" +
               $"&redirect_uri={WebUtility.UrlEncode(redirectUri)}" + // ← limpio, sin parámetros
               $"&code_challenge={WebUtility.UrlEncode(codeChallenge)}" +
               $"&code_challenge_method=S256" +
               $"&state={WebUtility.UrlEncode(signingId)}";
    }

    private string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
    }
}