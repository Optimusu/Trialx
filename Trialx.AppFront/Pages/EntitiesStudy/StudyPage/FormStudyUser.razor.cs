using Microsoft.AspNetCore.Components;
using Trialx.Domain.EntitiesStudy;

namespace Trialx.AppFront.Pages.EntitiesStudy.StudyPage;

public partial class FormStudyUser
{
    [Parameter, EditorRequired] public StudyUserDTO StudyUserDTO { get; set; } = null!;
    [Parameter, EditorRequired] public EventCallback OnSubmit { get; set; }
    [Parameter, EditorRequired] public EventCallback ReturnAction { get; set; }


}