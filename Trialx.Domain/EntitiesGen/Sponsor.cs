using System.ComponentModel.DataAnnotations;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitiesGen;

public class Sponsor
{
    [Key]
    public int SponsorId { get; set; }

    [MaxLength(100, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = "Sponsor")]
    public string Name { get; set; } = null!;

    [MaxLength(100, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Active")]
    public bool Active { get; set; }

    //Relaciones

    public ICollection<Study>? Studies { get; set; }
}