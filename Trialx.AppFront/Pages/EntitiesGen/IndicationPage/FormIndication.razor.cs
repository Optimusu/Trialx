using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.Domain.EntitiesGen;
using Trialx.Domain.Resources;

namespace Trialx.AppFront.Pages.EntitiesGen.IndicationPage;

public partial class FormIndication
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Parameter, EditorRequired] public Indication Indication { get; set; } = null!;
    [Parameter, EditorRequired] public EventCallback OnSubmit { get; set; }
    [Parameter, EditorRequired] public EventCallback ReturnAction { get; set; }
}