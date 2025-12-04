using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Services;

namespace Web.UI.Components.Layout
{
    public partial class MainLayout
    {
        [Inject]
        protected NavigationManager Nav { get; set; } = default!;
        private bool sidebarExpanded = true;

        private void Logout()
        {
            UserState.IsLoggedIn = false;
            UserState.CurrentUser = string.Empty;
            UserState.Token = string.Empty;
            UserState.Role = "User";

            Nav.NavigateTo("/login");
        }
    }
}