using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Components.Common;
using Web.UI.DTOs;
using Web.UI.Services;

namespace Web.UI.Components.Pages.Auth
{
    public partial class ResetPassword
    {
        [Inject] IAuthUiService AuthService { get; set; } = default!;
        [Inject] NavigationManager Nav { get; set; } = default!;
        [Inject] NotificationService NotificationService { get; set; } = default!;

        [SupplyParameterFromQuery]
        public string? Email { get; set; }

        private ResetPasswordRequestDto _model = new();
        private bool _isLoading = false;
        private AlertError _alertError = default!;

        protected override void OnInitialized()
        {
            if (!string.IsNullOrEmpty(Email))
            {
                _model.Email = Email;
            }
        }

        private async Task OnSubmit()
        {
            _isLoading = true;
            try
            {
                var result = await AuthService.ResetPassword(_model);

                if (result.Success)
                {
                    NotificationService.Notify(NotificationSeverity.Success, "Success", "Password reset successfully! Please login.");
                    Nav.NavigateTo("/login");
                }
                else
                {
                    if (_alertError != null) _alertError.Show(result.Message ?? "Invalid OTP or Request.");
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