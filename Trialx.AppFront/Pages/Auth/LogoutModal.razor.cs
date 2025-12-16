using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Trialx.AppFront.AuthenticationProviders;
using Trialx.AppFront.GenericModal;
using Trialx.AppFront.Helper;
using Trialx.Domain.Resources;
using Trialx.DomainLogic.ResponcesSec;

namespace Trialx.AppFront.Pages.Auth;

public partial class LogoutModal
{
    [Inject] private ILocalStorageService _localStorage { get; set; } = null!;
    [Inject] private ISessionServiceModel<SessionModelDTO> _sessionModel { get; set; } = null!;
    [Inject] private ILoginService LoginService { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private ModalService _modalService { get; set; } = null!;
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;

    private async Task ConfirmLogout()
    {
        await _sessionModel.ClearSessionAsync("SessionDTO");
        await _localStorage.RemoveItemAsync("lastActivity");
        await LoginService.LogoutAsync();

        Navigation.NavigateTo("/", forceLoad: true);
        _modalService.Close();
    }

    private void CloseModal()
    {
        _modalService.Close();
    }
}