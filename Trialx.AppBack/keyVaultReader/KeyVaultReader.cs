using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using System.Text.Json;

namespace Trialx.AppBack.keyVaultReader;

public class KeyVaultReader
{
    private readonly SecretClient _client;

    public KeyVaultReader(IConfiguration config)
    {
        var vaultUrl = "https://trialxappbackvault.vault.azure.net/";
        _client = new SecretClient(new Uri(vaultUrl), new DefaultAzureCredential());
    }

    public async Task<string> GetAsync(string key)
    {
        var secret = await _client.GetSecretAsync(key);
        return secret.Value.Value;
    }

    public async Task<Dictionary<string, string>> GetSectionAsync(string sectionPrefix)
    {
        var result = new Dictionary<string, string>();

        await foreach (var secretProperties in _client.GetPropertiesOfSecretsAsync())
        {
            if (secretProperties.Enabled != true) continue;
            if (secretProperties.Name.StartsWith(sectionPrefix + "--"))
            {
                var secret = await _client.GetSecretAsync(secretProperties.Name);
                var key = secretProperties.Name.Substring(sectionPrefix.Length + 2); // remove prefix and --
                result[key] = secret.Value.Value;
            }
        }

        return result;
    }

    public async Task<T> GetSectionAsAsync<T>(string sectionPrefix) where T : class, new()
    {
        var dict = await GetSectionAsync(sectionPrefix);
        var json = JsonSerializer.Serialize(dict);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<T>(json, options) ?? new T();
    }
}