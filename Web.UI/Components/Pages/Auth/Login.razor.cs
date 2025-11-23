using Microsoft.AspNetCore.Components;
using Web.UI.Components.Common;
using Web.UI.DTOs;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages.Auth
{
    public partial class Login
    {
        [Inject] IAuthUiService AuthService { get; set; } = default!;
        [Inject] NavigationManager Nav { get; set; } = default!;

        private LoginRequestDto _model = new();
        private bool _isLoading;
        private AlertError _alertError = default!;

        private async Task OnLogin(LoginRequestDto args)
        {
            _isLoading = true;
            _alertError.DismissAlert();

            var response = await AuthService.Login(args);

            _isLoading = false;

            if (response.Success)
            {
                // 1. Set State
                UserState.IsLoggedIn = true;
                UserState.CurrentUser = args.Email;
                UserState.Token = response.Data?.Token ?? "";

                // Ideally, the API returns the Role in the response.Data
                // If not, we decode the token (JWT) to find the "role" claim.
                // For this demo, let's assume the API sends it, or we do a simple check:
                if (args.Email.ToLower().Contains("admin"))
                {
                    UserState.Role = "Admin";
                }
                else
                {
                    UserState.Role = "User";
                }

                // 2. Smart Redirect based on Role
                if (UserState.Role == "Admin")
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
                _alertError.Show(response.Error ?? "Invalid Login Attempt");
            }
        }
    }
}