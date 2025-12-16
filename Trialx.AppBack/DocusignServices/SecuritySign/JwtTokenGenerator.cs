using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Trialx.DomainLogic.ResponcesSec;

namespace Trialx.AppBack.DocusignServices.SecuritySign;

public class JwtTokenGenerator
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _httpClientFactory;

    public JwtTokenGenerator(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _config = config;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string> GetAccessTokenAsync(DocuSignSettings _settings)
    {
        var clientId = _settings.ClientId;
        var userId = _settings.UserId;
        var tokenEndpoint = _settings.TokenEndpoint;
        var privateKeyPath = _settings.PrivateKeyPath;
        var _Audience = _settings.Audience;

        var rsa = RSA.Create();
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), privateKeyPath!);
        rsa.ImportFromPem(await File.ReadAllTextAsync(fullPath));

        var securityKey = new RsaSecurityKey(rsa);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.RsaSha256);

        var handler = new JwtSecurityTokenHandler();
        var now = DateTime.UtcNow;

        var claims = new[]
        {
        new Claim("sub", userId!),
        new Claim("scope", "signature impersonation")
    };

        var jwt = new JwtSecurityToken(
            issuer: clientId,
            audience: _Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(5),
            signingCredentials: credentials
        );

        var jwtString = handler.WriteToken(jwt);

        var client = _httpClientFactory.CreateClient();
        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:jwt-bearer",
            ["assertion"] = jwtString
        });

        var response = await client.PostAsync(tokenEndpoint, content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Status: " + response.StatusCode);
            Console.WriteLine("Body: " + responseBody);
            throw new Exception("Token exchange failed: " + responseBody);
        }

        var json = System.Text.Json.JsonDocument.Parse(responseBody);
        var token = json.RootElement.GetProperty("access_token").GetString();
        return token!;
    }
}