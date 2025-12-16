using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocCategoryPage;

public partial class EditEdocSubCategory
{
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    private EdocSubCategory? EdocSubCategory;

    private string BaseUrl = "/api/v1/edocSubcategories";
    private string BaseView = "/edoccategories";

    [Parameter] public Guid Id { get; set; } // EdocSubCategoryId
    [Parameter] public string? Title { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var responseHttp = await _repository.GetAsync<EdocSubCategory>($"{BaseUrl}/{Id}");
        bool errorHandler = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandler)
        {
            _navigationManager.NavigateTo($"{BaseView}");
            return;
        }
        EdocSubCategory = responseHttp.Response;
    }

    private async Task Edit()
    {
        var responseHttp = await _repository.PutAsync($"{BaseUrl}", EdocSubCategory);
        bool errorHandler = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandler)
        {
            _modalService.Close();
            _navigationManager.NavigateTo($"{BaseView}/{EdocSubCategory!.StudyId}");
            return;
        }
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{EdocSubCategory!.StudyId}", forceLoad: true);
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{EdocSubCategory!.StudyId}");
    }
}