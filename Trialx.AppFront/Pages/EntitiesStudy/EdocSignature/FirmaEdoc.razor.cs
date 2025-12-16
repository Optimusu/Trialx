using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Trialx.AppFront.Helper;
using Trialx.DomainLogic.DocusignDTO;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocSignature;

public partial class FirmaEdoc
{
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;

    [Parameter] public Guid? Id { get; set; }

    private string? Url { get; set; } = null!;

    private SigningResponse SigningResponse = new();

    protected override async Task OnInitializedAsync()
    {
        var BaseURl = $"/api/v1/docusign/start-signing?edocStudyId={Id}";
        var responseHTTP = await _repository.GetAsync<SigningResponse>(BaseURl);
        bool errorHandler = await _responseHandler.HandleErrorAsync(responseHTTP);
        if (errorHandler)
        {
            return;
        }
        SigningResponse = responseHTTP.Response!;
        Url = SigningResponse.SigningUrl;
    }
}