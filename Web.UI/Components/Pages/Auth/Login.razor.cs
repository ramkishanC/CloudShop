using Microsoft.AspNetCore.Components;
using Web.UI.Client;
using Web.UI.Components.Common;
using Web.UI.DTOs;
using Web.UI.Enums;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages.Auth
{
    public partial class Login
    {
        [Inject] IAuthUiService AuthService { get; set; } = default!;
        [Inject] NavigationManager Nav { get; set; } = default!;
        [Inject] ApiClient ApiClient { get; set; } = default!;

        private LoginRequestDto _model = new();
        private bool _isLoading;
        private AlertError _alertError = default!;

        private async Task OnLogin(LoginRequestDto args)
        {
            _isLoading = true;
            if (_alertError != null) _alertError.DismissAlert();

            try
            {
                var response = await AuthService.Login(args);

                if (response.Success && response.Data != null)
                {
                    UserState.SetState(response.Data.Email, response.Data.Token, response.Data.Role);

                    ApiClient.SetAuthToken(response.Data.Token);

                    if (UserState.Role == UserRole.Admin)
                    {
                        Nav.NavigateTo("/admin/dashboard");
                    }
                    else
                    {
                        Nav.NavigateTo(PageRoutes.Home);
                    }
                }
                else
                {
                    if (_alertError != null)
                        _alertError.Show(response.Message ?? "Invalid Login Attempt");
                }
            }
            catch (Exception ex)
            {
                if (_alertError != null) _alertError.Show(ex.Message);
            }
            finally
            {
                _isLoading = false;
            }
        }
    }
}