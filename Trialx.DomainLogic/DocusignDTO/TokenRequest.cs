namespace Trialx.DomainLogic.DocusignDTO;

public class TokenRequest
{
    public string Code { get; set; } = string.Empty;
    public string CodeVerifier { get; set; } = string.Empty;
}