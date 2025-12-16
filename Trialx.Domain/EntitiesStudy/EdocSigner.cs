using System.ComponentModel.DataAnnotations;
using Trialx.Domain.EntitesSoftSec;
using Trialx.Domain.Entities;

namespace Trialx.Domain.EntitiesStudy;

public class EdocSigner
{
    [Key]
    public Guid EdocSignerId { get; set; }
    public Guid EdocStudyId { get; set; }
    public Guid UsuarioId { get; set; }
    public DateTime? Created { get; set; }
    public DateTime? DateSigned { get; set; }
    public bool? Signated { get; set; }

    //Relaciones

    public int CorporationId { get; set; }
    public Corporation? Corporation { get; set; }

    public EdocStudy? EdocStudy { get; set; }
    public Usuario? Usuario { get; set; }
}