using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.StudyPage;

public partial class CreateEdocCategory
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    //Parameters

    [Parameter] public Guid Id { get; set; }  //StudyId
    [Parameter] public string? Title { get; set; }

    private EdocCategory EdocCategory = new();

    private string BaseUrl = "/api/v1/edoccategories";
    private string BaseView = "/studies/edoccategory";

    private async Task Create()
    {
        EdocCategory.StudyId = Id;
        var responseHttp = await _repository.PostAsync($"{BaseUrl}", EdocCategory);
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled) return;

        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_CreateSuccessTitle)], Localizer[nameof(Resource.msg_CreateSuccessMessage)], SweetAlertIcon.Success);
        _modalService.Close();
        _navigationManager.NavigateTo("/");
        _navigationManager.NavigateTo($"{BaseView}/{Id}");
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo("/");
        _navigationManager.NavigateTo($"{BaseView}/{Id}");
    }
}