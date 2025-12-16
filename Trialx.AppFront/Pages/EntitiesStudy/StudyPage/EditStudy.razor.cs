using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.StudyPage;

public partial class EditStudy
{
    //Services

    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    //Parameters

    [Parameter] public Guid Id { get; set; }
    [Parameter] public string? Title { get; set; } = "Edit Study";

    //Local State

    private Study? _study;
    private const string BaseUrl = "/api/v1/studies";
    private const string BaseView = "/studies";
    private bool isProcessing = false;

    protected override async Task OnInitializedAsync()
    {
        var responseHttp = await _repository.GetAsync<Study>($"{BaseUrl}/{Id}");
        if (await _responseHandler.HandleErrorAsync(responseHttp)) return;

        _study = responseHttp.Response;
    }

    private async Task Edit()
    {
        isProcessing = true;
        var responseHttp = await _repository.PutAsync($"{BaseUrl}", _study);
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled)
        {
            isProcessing = false;
            return;
        }

        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_UpdateSuccessTitle)], Localizer[nameof(Resource.msg_UpdateSuccessMessage)], SweetAlertIcon.Success);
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