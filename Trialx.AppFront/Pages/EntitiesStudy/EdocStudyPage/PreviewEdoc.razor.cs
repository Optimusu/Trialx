using Microsoft.AspNetCore.Components;
using System.Text;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocStudyPage;

public partial class PreviewEdoc
{
    [Parameter] public string? idfile { get; set; } = null!;
    private string file { get; set; } = null!;

    protected override void OnInitialized()
    {
        if (!string.IsNullOrWhiteSpace(idfile))
        {
            var bytes = Convert.FromBase64String(idfile);
            file = Encoding.UTF8.GetString(bytes);
        }

    }
}