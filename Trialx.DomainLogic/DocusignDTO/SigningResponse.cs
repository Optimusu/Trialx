namespace Trialx.DomainLogic.DocusignDTO;

public class SigningResponse
{
    public string SigningUrl { get; set; } = default!;
    public Guid State { get; set; }
}