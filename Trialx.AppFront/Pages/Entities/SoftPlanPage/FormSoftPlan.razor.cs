using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.Domain.Entities;
using Trialx.Domain.Resources;

namespace Trialx.AppFront.Pages.Entities.SoftPlanPage;

public partial class FormSoftPlan
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Parameter, EditorRequired] public SoftPlan SoftPlan { get; set; } = null!;
    [Parameter, EditorRequired] public EventCallback OnSubmit { get; set; }
    [Parameter, EditorRequired] public EventCallback ReturnAction { get; set; }
}