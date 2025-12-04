using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Services; // Ensure this matches where your UserState class is

namespace Web.UI.Components.Layout
{
    public partial class MainLayout
    {
        [Inject]
        protected NavigationManager Nav { get; set; } = default!;
        private bool sidebarExpanded = true;

        private void Logout()
        {
            // 1. Clear the global user state
            UserState.IsLoggedIn = false;
            UserState.CurrentUser = string.Empty;
            UserState.Token = string.Empty;
            UserState.Role = "User";

            // 2. Redirect back to login page
            Nav.NavigateTo("/login");
        }
    }
}