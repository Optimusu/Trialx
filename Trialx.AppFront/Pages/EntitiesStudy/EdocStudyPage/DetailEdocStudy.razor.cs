using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocStudyPage;

public partial class DetailEdocStudy
{
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;

    //Parameters

    [Parameter] public Guid Id { get; set; } //EdocStudyId
    [Parameter] public string? Title { get; set; }

    //Local State

    private EdocStudy? EdocStudy;
    private const string BaseUrl = "/api/v1/edocstudies";
    private const string BaseView = "/studies/edoccategory";

    protected override async Task OnInitializedAsync()
    {
        var responseHttp = await _repository.GetAsync<EdocStudy>($"{BaseUrl}/{Id}");
        if (await _responseHandler.HandleErrorAsync(responseHttp)) return;

        EdocStudy = responseHttp.Response;
    }

    private void Edit()
    {
    }

    private void Return()
    {
        _modalService.Close();
        _navigationManager.NavigateTo($"{BaseView}/{EdocStudy!.EdocStudyId}");
    }
}