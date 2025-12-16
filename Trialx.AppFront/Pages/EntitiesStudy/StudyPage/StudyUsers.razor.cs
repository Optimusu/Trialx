using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.StudyPage;

public partial class StudyUsers
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    [Parameter] public Guid Id { get; set; }  //StudyId
    [Parameter] public string? Title { get; set; }

    //Local State

    private StudyUserDTO StudyUserDTO = new();
    private string BaseUrl = "/api/v1/studies/userstudy";
    private string BaseView = "/studies";
    private bool isProcessing = false;

    protected override async Task OnInitializedAsync()
    {
        await LoadComboUsuario();
    }

    private async Task LoadComboUsuario()
    {
        var responseHTTP = await _repository.GetAsync<StudyUserDTO>($"api/v1/generalpoints/StudyUsuarios/{Id}");
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHTTP);
        if (errorHandled)
        {
            _navigationManager.NavigateTo($"/studies");
            return;
        }
        StudyUserDTO = responseHTTP.Response!;
    }

    private async Task Create()
    {
        isProcessing = true;
        StudyUserDTO.StudyId = Id;
        var responseHttp = await _repository.PostAsync($"{BaseUrl}", StudyUserDTO);
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled)
        {
            isProcessing = false;
            return;
        }

        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_CreateSuccessTitle)], Localizer[nameof(Resource.msg_CreateSuccessMessage)], SweetAlertIcon.Success);
        _modalService.Close();
        _navigationManager.NavigateTo("/dashboard");
        _navigationManager.NavigateTo("/studies");
        _navigationManager.NavigateTo(BaseView);
        isProcessing = false;
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo("/dashboard");
        _navigationManager.NavigateTo("/studies");
    }
}