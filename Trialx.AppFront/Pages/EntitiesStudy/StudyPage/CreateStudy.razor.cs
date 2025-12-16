using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.StudyPage;

public partial class CreateStudy
{
    //Services

    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    //Parameters

    [Parameter] public string? Title { get; set; } = "Create Study";

    //Local State

    private Study _study = new() { Active = true };
    private string BaseUrl = "/api/v1/studies";
    private string BaseView = "/studies";
    private bool isProcessing = false;

    private async Task Create()
    {
        isProcessing = true;
        var responseHttp = await _repository.PostAsync($"{BaseUrl}", _study);
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled)
        {
            isProcessing = false;
            return;
        }

        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_CreateSuccessTitle)], Localizer[nameof(Resource.msg_CreateSuccessMessage)], SweetAlertIcon.Success);
        _modalService.Close();
        _navigationManager.NavigateTo("/");
        _navigationManager.NavigateTo(BaseView);
        isProcessing = false;
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo("/");
        _navigationManager.NavigateTo($"{BaseView}");
    }
}