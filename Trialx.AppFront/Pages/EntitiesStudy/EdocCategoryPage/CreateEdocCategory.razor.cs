using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocCategoryPage;

public partial class CreateEdocCategory
{
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    private EdocCategory EdocCategory = new();

    private string BaseUrl = "/api/v1/edoccategories";
    private string BaseView = "/edoccategories";

    [Parameter] public Guid Id { get; set; }
    [Parameter] public string? Title { get; set; }

    private async Task Create()
    {
        EdocCategory.StudyId = Id;
        var responseHttp = await _repository.PostAsync($"{BaseUrl}", EdocCategory);
        bool errorHandler = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandler)
        {
            _modalService.Close();
            _navigationManager.NavigateTo($"{BaseView}/{Id}");
            return;
        }
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{Id}", forceLoad: true);
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{Id}");
    }
}