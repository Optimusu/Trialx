using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Trialx.Domain.EntitesSoftSec;
using Trialx.Domain.Entities;
using Trialx.Domain.Enum;

namespace Trialx.Domain.EntitiesStudy;

public class StudyUser
{
    [Key]
    public Guid StudyUserId { get; set; }

    public Guid StudyId { get; set; }

    public Guid UsuarioId { get; set; }

    //Relaciones

    public int CorporationId { get; set; }
    public Corporation? Corporation { get; set; }

    public Study? Study { get; set; }

    public Usuario? Usuario { get; set; }
}