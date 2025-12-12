using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.DTOs;
using Web.UI.Routes;

namespace Web.UI.Components.Pages.Admin
{
    public partial class Users
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private List<UserDto>? users;

        protected override async Task OnInitializedAsync()
        {
            await LoadUsers();
        }

        private async Task LoadUsers()
        {
            try { users = await Http.GetFromJsonAsync<List<UserDto>>(ApiRoutes.Users.GetAll); }
            catch { users = new List<UserDto>(); }
        }

        private async Task PromoteUser(UserDto user) => await UpdateRole(user, "Admin");
        private async Task DemoteUser(UserDto user) => await UpdateRole(user, "User");

        private async Task UpdateRole(UserDto user, string role)
        {
            var response = await Http.PutAsJsonAsync(ApiRoutes.Users.UpdateRole(user.Id), role);
            if (response.IsSuccessStatusCode)
            {
                Notify.Notify(NotificationSeverity.Success, "Updated", $"User is now {role}");
                await LoadUsers();
            }
            else
            {
                Notify.Notify(NotificationSeverity.Error, "Error", "Failed to update role");
            }
        }
    }
}
