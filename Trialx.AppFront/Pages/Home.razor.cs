using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using Trialx.AppFront.Helper;
using Trialx.Domain.Dashboard;
using Trialx.Domain.Resources;
using Trialx.HttpService;

namespace Trialx.AppFront.Pages;

public partial class Home
{
    [Inject] private IStringLocalizer<Resource> Localizer { get; set; } = null!;
    [Inject] private NavigationManager _navigationManager { get; set; } = null!;
    [Inject] private IRepository _repository { get; set; } = null!;
    [Inject] private HttpResponseHandler _responseHandler { get; set; } = null!;
    [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    private string? userRole;

    private DashBoardData DashBoardData = new();

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;
        if (user.Identity!.IsAuthenticated)
        {
            var roles = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value ?? string.Empty;
            userRole = roles;
            if (roles != "Admin")
            {
                var responseHTTP = await _repository.GetAsync<DashBoardData>($"api/v1/generalpoints/dashdata");
                bool errorHandled = await _responseHandler.HandleErrorAsync(responseHTTP);
                if (errorHandled)
                {
                    return;
                }
                DashBoardData = responseHTTP.Response!;
            }
        }
    }
}