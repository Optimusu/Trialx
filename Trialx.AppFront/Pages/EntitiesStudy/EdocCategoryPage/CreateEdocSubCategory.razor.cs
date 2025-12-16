using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocCategoryPage;

public partial class CreateEdocSubCategory
{
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    private EdocSubCategory EdocSubCategory = new();

    private string BaseUrl = "/api/v1/edocSubcategories";
    private string BaseView = "/edoccategories";

    [Parameter] public Guid Id { get; set; }  //EdocCategoryId
    [Parameter] public Guid StudyId { get; set; }  //StudyId
    [Parameter] public string? Title { get; set; }

    private async Task Create()
    {
        EdocSubCategory.EdocCategoryId = Id;
        EdocSubCategory.StudyId = StudyId;
        var responseHttp = await _repository.PostAsync($"{BaseUrl}", EdocSubCategory);
        bool errorHandler = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandler)
        {
            _modalService.Close();
            _navigationManager.NavigateTo($"{BaseView}/{StudyId}");
            return;
        }
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{StudyId}", forceLoad: true);
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{StudyId}");
    }
}