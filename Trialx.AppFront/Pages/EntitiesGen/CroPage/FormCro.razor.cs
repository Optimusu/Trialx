using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.Domain.EntitiesGen;
using Trialx.Domain.Resources;

namespace Trialx.AppFront.Pages.EntitiesGen.CroPage;

public partial class FormCro
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Parameter, EditorRequired] public Cro Cro { get; set; } = null!;
    [Parameter, EditorRequired] public EventCallback OnSubmit { get; set; }
    [Parameter, EditorRequired] public EventCallback ReturnAction { get; set; }
}