using System.ComponentModel.DataAnnotations;
using Trialx.Domain.Entities;
using Trialx.Domain.Enum;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitesSoftSec;

public class UsuarioRole
{
    [Key]
    public Guid UsuarioRoleId { get; set; }

    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = "Usuario")]
    public Guid UsuarioId { get; set; }

    [Display(Name = "Role")]
    public UserType UserType { get; set; }

    //Relaciones
    public int CorporationId { get; set; }

    public Corporation? Corporation { get; set; }

    public Usuario? Usuario { get; set; }
}