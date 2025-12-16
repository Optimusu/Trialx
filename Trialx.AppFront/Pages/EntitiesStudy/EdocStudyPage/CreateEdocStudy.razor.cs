using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.AppFront.Shared;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocStudyPage;

public partial class CreateEdocStudy
{
    //Services

    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    //Parameters

    [Parameter] public Guid Id { get; set; }  //EdocSubCategoryId
    [Parameter] public Guid Idstudy { get; set; }  //StudyId
    [Parameter] public string? Title { get; set; }

    //Local State

    private bool isLoading = false;
    private EdocStudy _edocStudy = new();
    private string BaseUrl = "/api/v1/edocstudies";
    private string BaseView = "/edoccategories";

    private async Task Create()
    {
        if (string.IsNullOrEmpty(_edocStudy.ImgBase64))
        {
            await _sweetAlert.FireAsync("Empty File", "Do you have to select a File...", SweetAlertIcon.Error);
            return;
        }
        isLoading = true;
        _edocStudy.EdocSubCategoryId = Id;
        _edocStudy.StudyId = Idstudy;
        var responseHttp = await _repository.PostAsync($"{BaseUrl}", _edocStudy);
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled)
        { isLoading = false; return; }

        isLoading = false;
        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_CreateSuccessTitle)], Localizer[nameof(Resource.msg_CreateSuccessMessage)], SweetAlertIcon.Success);
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{Idstudy}");
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{Idstudy}");
    }
}