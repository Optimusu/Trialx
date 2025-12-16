using System.ComponentModel.DataAnnotations;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitiesGen;

public class Cro
{
    [Key]
    public int CroId { get; set; }

    [MaxLength(100, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = "CRO")]
    public string Name { get; set; } = null!;

    [Display(Name = "Active")]
    public bool Active { get; set; }

    //Relaciones

    public ICollection<Study>? Studies { get; set; }
}