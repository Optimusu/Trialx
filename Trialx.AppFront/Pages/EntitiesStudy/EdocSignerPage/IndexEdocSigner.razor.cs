using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using System.Text;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocSignerPage;

public partial class IndexEdocSigner
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private IJSRuntime JS { get; set; } = null!;

    private string Filter { get; set; } = string.Empty;
    private HashSet<Guid> enabledSignatures = new();
    private int CurrentPage = 1;  //Pagina seleccionada
    private int TotalPages;      //Cantidad total de paginas
    private int PageSize = 25;  //Cantidad de registros por pagina

    private const string baseUrl = "api/v1/edocsigners";
    public List<EdocSigner>? EdocSigners { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await Cargar();
    }

    private bool IsSignatureEnabled(Guid EdocSignerId)
    {
        return enabledSignatures.Contains(EdocSignerId);
    }

    private async Task SelectedPage(int page)
    {
        CurrentPage = page;
        await Cargar(page);
    }

    private async Task SetFilterValue(string value)
    {
        Filter = value;
        await Cargar();
    }

    private async Task Cargar(int page = 1)
    {
        var url = $"{baseUrl}?page={page}&recordsnumber={PageSize}";
        if (!string.IsNullOrWhiteSpace(Filter))
        {
            url += $"&filter={Filter}";
        }
        var responseHttp = await _repository.GetAsync<List<EdocSigner>>(url);
        // Centralizamos el manejo de errores
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled)
        {
            _navigationManager.NavigateTo("/");
            return;
        }

        EdocSigners = responseHttp.Response;
        TotalPages = int.Parse(responseHttp.HttpResponseMessage.Headers.GetValues("Totalpages").FirstOrDefault()!);
    }

    private void SignDocAsync(Guid edocStudyId)
    {
        _navigationManager.NavigateTo($"/firma/{edocStudyId}");
    }

    private async Task ViewDocAsync(string fileName, string nameOriginal, string containerName, Guid EdocSignerId)
    {
        var response = await _repository.GetPreviewUrlAsync(containerName, fileName, nameOriginal);
        if (!response.Error)
        {
            var dto = response.Response;
            var encodedUrl = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto!.Url));
            var LinkUrl = $"/previewEdoc/{encodedUrl}";
            await JS.InvokeVoidAsync("open", LinkUrl, "_Blank");

            enabledSignatures.Add(EdocSignerId); // ? aquí estaba el error
            StateHasChanged();
        }
    }
}