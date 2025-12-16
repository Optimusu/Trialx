using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocCategoryPage;

public partial class FormEdocCategory
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Parameter, EditorRequired] public EdocCategory EdocCategory { get; set; } = null!;
    [Parameter, EditorRequired] public EventCallback OnSubmit { get; set; }
    [Parameter, EditorRequired] public EventCallback ReturnAction { get; set; }
}