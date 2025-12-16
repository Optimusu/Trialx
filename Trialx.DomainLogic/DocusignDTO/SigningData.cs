namespace Trialx.DomainLogic.DocusignDTO;

public class SigningData
{
    public string FileBase64 { get; set; } = default!;
    public string FileName { get; set; } = default!;
    public string File { get; set; } = default!;
    public string EdocContainer { get; set; } = default!;
    public string MimeType { get; set; } = default!;
    public Guid EdocStudyId { get; set; }
    public DateTime Timestamp { get; set; }
    public Guid? UserId { get; set; }

    public string? AccessToken { get; set; } //Para Recuperar Docuement
    public string? EnvelopeId { get; set; }  //Trazabilidad completa
}