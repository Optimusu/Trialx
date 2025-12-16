using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using System.Text;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.AppFront.Pages.EntitiesStudy.EdocStudyPage;
using Trialx.Domain.EntitiesStudy;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages.EntitiesStudy.EdocCategoryPage;

public partial class IndexEdocCategory
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService _sweetAlert { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;
    [Inject] private IJSRuntime JS { get; set; } = null!;

    [Parameter] public Guid Id { get; set; } //StudyId

    private string TableEdocStudies = string.Empty;
    private List<EdocStudy>? EdocStudies = new();
    private List<EdocCategory>? EdocCategories;
    private Study Study = new();

    //para manejar el Recall de los Edoc de la SubCategoria

    private Guid IdEdocSubCategory = Guid.Empty;
    private string NameCategory = string.Empty;
    private string NameSubCategory = string.Empty;
    private string NameSubContainer = string.Empty;

    private Dictionary<Guid, bool> ExpandedCategories = new();
    private Dictionary<Guid, List<EdocSubCategory>> EdocSubCategoryByCategory = new();

    private const string BaseUrl = "/api/v1/edoccategories";
    private const string BaseSubUrl = "/api/v1/edocSubcategories";
    private const string BaseEdocUrl = "/api/v1/edocstudies";
    private const string BaseView = "/studies/edoccategory";
    private const string BaseUrlStudy = "api/v1/studies";

    protected override async Task OnInitializedAsync()
    {
        await Cargar();
        await CargarStudy();
    }

    private async Task Cargar()
    {
        var url = $"{BaseUrl}?guidid={Id}";
        var responseHttp = await _repository.GetAsync<List<EdocCategory>>(url);
        // Centralizamos el manejo de errores
        bool errorHandled = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandled)
        {
            _navigationManager.NavigateTo("/studies");
            return;
        }

        EdocCategories = responseHttp.Response;
    }

    private async Task CargarStudy()
    {
        var responseHttp = await _repository.GetAsync<Study>($"{BaseUrlStudy}/{Id}");
        if (await _responseHandler.HandleErrorAsync(responseHttp)) return;

        Study = responseHttp.Response!;
    }

    private async Task HandleSubcategoryClick(Guid EdocSubCategoryId, string CategoryName, string Subcategory, string SubContainer)
    {
        var url = $"api/v1/edocstudies?guidid={EdocSubCategoryId}";
        var responseHttp = await _repository.GetAsync<List<EdocStudy>>(url);
        if (responseHttp == null || responseHttp.Response == null)
        {
            await _sweetAlert.FireAsync("Error", "No se pudo cargar los documentos.", SweetAlertIcon.Error);
            return;
        }

        EdocStudies = responseHttp.Response;
        TableEdocStudies = $"{CategoryName} - {Subcategory}";
        IdEdocSubCategory = EdocSubCategoryId;
        NameCategory = CategoryName;
        NameSubCategory = Subcategory;
        NameSubContainer = SubContainer;
    }

    private async Task ToggleEdocStudiesAsync(Guid categoryId)
    {
        if (ExpandedCategories.ContainsKey(categoryId))
            ExpandedCategories[categoryId] = !ExpandedCategories[categoryId];
        else
            ExpandedCategories[categoryId] = true;

        if (ExpandedCategories[categoryId] && !EdocSubCategoryByCategory.ContainsKey(categoryId))
        {
            var url = $"api/v1/edocSubcategories?guidid={categoryId}";
            var response = await _repository.GetAsync<List<EdocSubCategory>>(url);
            bool errorHandled = await _responseHandler.HandleErrorAsync(response);
            if (!errorHandled)
            {
                EdocSubCategoryByCategory[categoryId] = response.Response ?? new();
            }
        }
    }

    private async Task DownDocAsync(string fileName, string nameOriginal)
    {
        var container = NameSubContainer;
        var response = await _repository.GetDownloadUrlAsync(container, fileName, nameOriginal);
        if (!response.Error)
        {
            var dto = response.Response;
            var LinkUrl = dto!.Url;
            await JS.InvokeVoidAsync("open", LinkUrl, "_Blank");
        }
    }

    private void SignDocAsync(Guid edocStudyId)
    {
        _navigationManager.NavigateTo($"/firma/{edocStudyId}");
    }

    private async Task ViewDocAsync(string fileName, string nameOriginal)
    {
        var container = NameSubContainer;
        var response = await _repository.GetPreviewUrlAsync(container, fileName, nameOriginal);
        if (!response.Error)
        {
            var dto = response.Response;
            var encodedUrl = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto!.Url));
            var LinkUrl = $"/previewEdoc/{encodedUrl}";
            await JS.InvokeVoidAsync("open", LinkUrl, "_Blank");
        }
    }

    private async Task ShowNewEdocAsync(Guid? id = null)
    {
        var parameters = new Dictionary<string, object>
            {
                { "Id", id! },  //mandamos el EdocSubCategoryId
                { "Idstudy", Id}, //mandamos el StudyId
                { "Title", $"{Localizer[nameof(Resource.Create_Document)]}"   }
            };
        await _modalService.ShowAsync<CreateEdocStudy>(parameters);
    }

    private async Task ShowModalSubEditAsync(Guid? id = null)
    {
        var parameters = new Dictionary<string, object>
            {
                { "Id", id! },  //mandamos el EdocSubCategoryId
                { "Title", $"{Localizer[nameof(Resource.Create_SubCategory)]}"   }
            };
        await _modalService.ShowAsync<EditEdocSubCategory>(parameters);
    }

    private async Task ShowNewSubAsync(Guid? id = null)
    {
        var parameters = new Dictionary<string, object>
            {
                { "Id", id! },  //mandamos el EdocCategoryId
                { "StudyId", Study.StudyId }, //mandamos el StudyId
                { "Title", $"{Localizer[nameof(Resource.Create_SubCategory)]}"   }
            };
        await _modalService.ShowAsync<CreateEdocSubCategory>(parameters);
    }

    //Para la Editar EdocStudy
    private async Task ShowEditEdocAsync(Guid? id = null, bool isEdit = false)
    {
        var parameters = new Dictionary<string, object>
            {
                { "Id", id! },  //mandamos el EdocStudyId
                { "Title", $"{Localizer[nameof(Resource.Edit_EdocStudy)]}"   }
            };
        await _modalService.ShowAsync<EditEdocStudy>(parameters);
    }

    private async Task ShowModalAsync(Guid? id = null, bool isEdit = false)
    {
        if (isEdit)
        {
            var parameters = new Dictionary<string, object>
            {
                { "Id", id! },  //mandamos el EdocCategoryId
                { "Title", $"{Localizer[nameof(Resource.Edit_Category)]}"   }
            };
            await _modalService.ShowAsync<EditEdocCategory>(parameters);
        }
        else
        {
            var parameters = new Dictionary<string, object>
            {
                { "Id", id! },  //mandamos el StyudyId
                { "Title",$"{Localizer[nameof(Resource.Create_Category)]}"   }
            };
            await _modalService.ShowAsync<CreateEdocCategory>(parameters);
        }
    }

    private async Task DeleteAsync(Guid id)
    {
        var result = await _sweetAlert.FireAsync(new SweetAlertOptions
        {
            Title = Localizer[nameof(Resource.msg_DeleteTitle)],
            Text = Localizer[nameof(Resource.msg_DeleteMessage)],
            Icon = SweetAlertIcon.Question,
            ShowCancelButton = true,
            ConfirmButtonText = Localizer[nameof(Resource.msg_DeleteConfirmButton)],
            CancelButtonText = Localizer[nameof(Resource.ButtonCancel)]
        });

        if (result.IsDismissed || result.Value != "true")
            return;

        var responseHttp = await _repository.DeleteAsync($"{BaseEdocUrl}/{id}");
        var errorHandler = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandler)
            return;

        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_DeleteConfirmationTitle)], Localizer[nameof(Resource.msg_DeleteConfirmationText)], SweetAlertIcon.Success);
        StateHasChanged();
        await HandleSubcategoryClick(IdEdocSubCategory, NameCategory, NameSubCategory, NameSubContainer);
    }

    private async Task DeleteSubCategoryAsync(Guid id)
    {
        var result = await _sweetAlert.FireAsync(new SweetAlertOptions
        {
            Title = Localizer[nameof(Resource.msg_DeleteTitle)],
            Text = Localizer[nameof(Resource.msg_DeleteMessage)],
            Icon = SweetAlertIcon.Question,
            ShowCancelButton = true,
            ConfirmButtonText = Localizer[nameof(Resource.msg_DeleteConfirmButton)],
            CancelButtonText = Localizer[nameof(Resource.ButtonCancel)]
        });

        if (result.IsDismissed || result.Value != "true")
            return;

        var responseHttp = await _repository.DeleteAsync($"{BaseSubUrl}/{id}");
        var errorHandler = await _responseHandler.HandleErrorAsync(responseHttp);
        if (errorHandler)
            return;

        await _sweetAlert.FireAsync(Localizer[nameof(Resource.msg_DeleteConfirmationTitle)], Localizer[nameof(Resource.msg_DeleteConfirmationText)], SweetAlertIcon.Success);
        StateHasChanged();
    }
}