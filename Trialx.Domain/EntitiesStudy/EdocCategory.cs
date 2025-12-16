using System.ComponentModel.DataAnnotations;
using Trialx.Domain.Entities;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitiesStudy;

public class EdocCategory
{
    [Key]
    public Guid EdocCategoryId { get; set; }

    [MaxLength(100, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = nameof(Resource.EdocCategory), ResourceType = typeof(Resource))]
    public string Name { get; set; } = null!;

    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    public Guid StudyId { get; set; }

    //Relaciones
    public int CorporationId { get; set; }

    public Corporation? Corporation { get; set; }

    public Study? Study { get; set; }

    public ICollection<EdocSubCategory>? EdocSubCategories { get; set; }
}