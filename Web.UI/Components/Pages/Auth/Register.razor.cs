using Microsoft.AspNetCore.Components;
using Web.UI.Components.Common;
using Web.UI.DTOs;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages.Auth
{
    public partial class Register
    {
        [Inject] IAuthUiService AuthService { get; set; } = default!;
        [Inject] NavigationManager Nav { get; set; } = default!;

        private RegisterRequestDto _model = new();
        private bool _isLoading;
        private AlertError _alertError = default!;
        private AlertSuccess _alertSuccess = default!;

        private async Task OnRegister(RegisterRequestDto args)
        {
            _isLoading = true;
            _alertError.DismissAlert();

            var response = await AuthService.Register(args);

            _isLoading = false;

            if (response.Success)
            {
                _alertSuccess.Show("Account created! Redirecting...");
                await Task.Delay(2000);
                Nav.NavigateTo(PageRoutes.Login);
            }
            else
            {
                _alertError.Show(response.Error ?? "Registration failed.");
            }
        }
    }
}