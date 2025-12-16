using System.ComponentModel.DataAnnotations;
using Trialx.Domain.Resources;

namespace Trialx.Domain.EntitiesGen;

public class DocumentType
{
    [Key]
    public int DocumentTypeId { get; set; }

    [MaxLength(50, ErrorMessageResourceName = nameof(Resource.Validation_MaxLength), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = "Docuemnt Type")]
    public string DocumentName { get; set; } = null!;

    [Display(Name = "Active")]
    public bool Active { get; set; }
}