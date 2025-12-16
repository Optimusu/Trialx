using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocStudyPage;

public partial class EditEdocStudy
{
    //Services

    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    //Parameters

    [Parameter] public Guid Id { get; set; } //EdocStudyId
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? CurrentFileName { get; set; }

    //Local State

    private bool isLoading = false;
    private EdocStudy? EdocStudy;
    private const string BaseUrl = "/api/v1/edocstudies";
    private const string BaseView = "/edoccategories";

    protected override async Task OnInitializedAsync()
    {
        var responseHttp = await _repository.GetAsync<EdocStudy>($"{BaseUrl}/{Id}");
        if (await _responseHandler.HandleErrorAsync(responseHttp)) return;

        EdocStudy = responseHttp.Response;
        CurrentFileName = EdocStudy!.FileNameOriginal;
    }

    private async Task Edit()
    {
        //if (string.IsNullOrEmpty(EdocStudy!.ImgBase64))
        //{
        //    await _sweetAlert.FireAsync("Empty File", "Do you have to select a File...", SweetAlertIcon.Error);
        //    return;
        //}
        if (!string.IsNullOrWhiteSpace(EdocStudy!.ImgBase64))
        {
            if (EdocStudy.FileNameOriginal != CurrentFileName)
            {
                await _sweetAlert.FireAsync("Name mismatch", "The new filename differs from the saved version. To proceed with an update, the names must match, or you may add it as a new entry.", SweetAlertIcon.Warning);
                return;
            }
        }
        isLoading = true;
        var responseHttp = await _repository.PutAsync($"{BaseUrl}", EdocStudy);
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled) { isLoading = false; return; }
        ;

        isLoading = false;
        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_UpdateSuccessTitle)], Localizer[nameof(Resource.msg_UpdateSuccessMessage)], SweetAlertIcon.Success);
        _modalService.Close();
        _navigationManager.NavigateTo("/dashboard");
        _navigationManager.NavigateTo($"{BaseView}/{EdocStudy!.StudyId}");
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo("/dashboard");
        _navigationManager.NavigateTo($"{BaseView}/{EdocStudy!.StudyId}");
    }
}