using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Enum;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocStudyPage;

public partial class FormEdocStudy
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Parameter, EditorRequired] public EdocStudy EdocStudy { get; set; } = null!;
    [Parameter, EditorRequired] public EventCallback OnSubmit { get; set; }
    [Parameter, EditorRequired] public EventCallback ReturnAction { get; set; }
    [Parameter, EditorRequired] public bool IsEditControl { get; set; }

    private List<IntItemModel>? ListStatus;
    private IntItemModel? selectStatus;
    private DateTime? DateMin = new DateTime(2025, 1, 1);

    protected override async Task OnInitializedAsync()
    {
        await LoadStatus();
        await LoadComboUsuario();
    }

    private async Task LoadComboUsuario()
    {
        if (!IsEditControl)
        {
            var responseHTTP = await _repository.GetAsync<List<GuidItemModel>>($"api/v1/generalpoints/ComboUsuarios/{EdocStudy.StudyId}");
            bool errorHandled = await _responseHandler.HandleErrorAsync(responseHTTP);
            if (errorHandled)
            {
                _navigationManager.NavigateTo($"/edoccategories/{EdocStudy.StudyId}");
                return;
            }
            EdocStudy.NotSelectedUser = responseHTTP.Response!;
        }
    }

    private async Task LoadStatus()
    {
        var responseHTTP = await _repository.GetAsync<List<IntItemModel>>($"api/v1/generalpoints/ComboStatus");
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHTTP);
        if (errorHandled)
        {
            _navigationManager.NavigateTo($"/edoccategories/{EdocStudy.StudyId}");
            return;
        }
        ListStatus = responseHTTP.Response;
        var nomStatus = EdocStudy.EdocStatus.ToString();
        if (IsEditControl)
        {
            if (string.IsNullOrEmpty(nomStatus))
            {
                selectStatus = ListStatus?.FirstOrDefault(x => x.Value == 0);
            }
            else
            {
                selectStatus = ListStatus?.FirstOrDefault(x => x.Name == nomStatus);
            }
        }
        else
        {
            selectStatus = ListStatus?.FirstOrDefault(x => x.Value == 0);
        }
    }

    private void EdocStatusChanged(ChangeEventArgs e)
    {
        if (int.TryParse(e?.Value?.ToString(), out int modelo))
        {
            if (modelo == 1) { EdocStudy.EdocStatus = EdocStatus.Blank; }
            if (modelo == 2) { EdocStudy.EdocStatus = EdocStatus.Current; }
            if (modelo == 3) { EdocStudy.EdocStatus = EdocStatus.Revision; }
            if (modelo == 4) { EdocStudy.EdocStatus = EdocStatus.Approved; }
            if (modelo == 5) { EdocStudy.EdocStatus = EdocStatus.Obsolete; }
            if (modelo == 5) { EdocStudy.EdocStatus = EdocStatus.Signed; }
        }
    }

    private async Task HandleFile(IBrowserFile file)
    {
        // Puedes guardar el archivo, convertirlo a base64, etc.
        var buffer = new byte[file.Size];
        await file.OpenReadStream().ReadAsync(buffer);
        var base64 = Convert.ToBase64String(buffer);
        EdocStudy.FileNameOriginal = file.Name;
        EdocStudy.ImgBase64 = base64;
    }
}