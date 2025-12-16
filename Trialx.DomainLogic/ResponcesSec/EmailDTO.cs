using System.ComponentModel.DataAnnotations;
using Trialx.Domain.Resources;

namespace Trialx.DomainLogic.ResponcesSec;

public class EmailDTO
{
    [EmailAddress(ErrorMessageResourceName = nameof(Resource.Validation_InvalidEmail), ErrorMessageResourceType = typeof(Resource))]
    [Required(ErrorMessageResourceName = nameof(Resource.Validation_Required), ErrorMessageResourceType = typeof(Resource))]
    [Display(Name = "Email")]
    public string UserName { get; set; } = null!;
}