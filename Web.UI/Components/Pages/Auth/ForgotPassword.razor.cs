using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Components.Common;
using Web.UI.Services;

namespace Web.UI.Components.Pages.Auth
{
    public partial class ForgotPassword
    {
        [Inject] IAuthUiService AuthService { get; set; } = default!;
        [Inject] NavigationManager Nav { get; set; } = default!;

        private string _email = "";
        private bool _isLoading = false;
        private AlertError _alertError = default!;

        private async Task OnSubmit()
        {
            _isLoading = true;
            try
            {
                var result = await AuthService.ForgotPassword(_email);
                if (result.Success)
                {
                    // Navigate to Reset Password page, passing the email
                    Nav.NavigateTo($"/reset-password?email={_email}");
                }
                else
                {
                    if (_alertError != null) _alertError.Show(result.Message ?? "Failed to send OTP.");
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