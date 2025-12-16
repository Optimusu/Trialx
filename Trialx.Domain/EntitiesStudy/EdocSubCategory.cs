using System.ComponentModel.DataAnnotations;
using Trialx.Domain.Entities;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitiesStudy;

public class EdocSubCategory
{
    [Key]
    public Guid EdocSubCategoryId { get; set; }

    [MaxLength(100, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = nameof(Resource.EdocCategory), ResourceType = typeof(Resource))]
    public string Name { get; set; } = null!;

    [MaxLength(70, ErrorMessageResourceName = "Validation_MaxLength", ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = nameof(Resource.Container), ResourceType = typeof(Resource))]
    public string? NameContainer { get; set; }

    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    public Guid EdocCategoryId { get; set; }

    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    public Guid StudyId { get; set; }

    //Relaciones
    public int CorporationId { get; set; }

    public Corporation? Corporation { get; set; }

    public Study? Study { get; set; }

    public EdocCategory? EdocCategory { get; set; }

    public ICollection<EdocStudy>? EdocStudies { get; set; }
}