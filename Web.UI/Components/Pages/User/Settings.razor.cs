using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.DTOs;
using Web.UI.Models;
using Web.UI.Services;

namespace Web.UI.Components.Pages.User
{
    public partial class Settings
    {
        [Inject] protected IAuthUiService AuthService { get; set; } = default!;
        [Inject] protected NotificationService NotificationService { get; set; } = default!;

        private ChangePasswordModel passwordModel = new();
        private bool isBusy = false;
        private bool notificationsOrder = true;

        private async Task HandlePasswordChange()
        {
            isBusy = true;

            try
            {
                var request = new ChangePasswordRequestDto
                {
                    CurrentPassword = passwordModel.CurrentPassword,
                    NewPassword = passwordModel.NewPassword
                };

                var response = await AuthService.ChangePassword(request);

                if (response.Success)
                {
                    NotificationService.Notify(NotificationSeverity.Success, "Success", "Password updated successfully.");
                    passwordModel = new();
                }
                else
                {
                    NotificationService.Notify(NotificationSeverity.Error, "Error", response.Message ?? "Failed to update password.");
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(NotificationSeverity.Error, "Error", "An unexpected error occurred.");
            }
            finally
            {
                isBusy = false;
            }
        }


    }
}