using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.DTOs;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Services;

namespace Web.UI.Components.Pages.Auth
{
    public partial class UserProfile
    {
        [Inject] protected IAuthUiService AuthService { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private UserProfileDto profile = new();
        private bool isLoading = true;
        private bool isSaving = false;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var response = await AuthService.GetProfile();
                if (response.Success && response.Data != null)
                {
                    profile = response.Data;
                }
                else
                {
                    Notify.Notify(NotificationSeverity.Error, "Error", response.Message ?? "Could not load profile.");
                }
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Error", ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task HandleSubmit()
        {
            isSaving = true;
            try
            {
                var response = await AuthService.UpdateProfile(profile);
                if (response.Success)
                {
                    Notify.Notify(NotificationSeverity.Success, "Success", "Profile updated successfully!");
                }
                else
                {
                    Notify.Notify(NotificationSeverity.Error, "Error", response.Message ?? "Update failed.");
                }
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Error", ex.Message);
            }
            finally
            {
                isSaving = false;
            }
        }
    }
}