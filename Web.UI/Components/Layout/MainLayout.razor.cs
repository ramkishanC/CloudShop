using Microsoft.AspNetCore.Components;
using Web.UI.Services;

namespace Web.UI.Components.Layout
{
    public partial class MainLayout
    {
        [Inject] NavigationManager Nav { get; set; } = default!;

        private bool sidebarExpanded = true;

        private void Logout()
        {
            UserState.Logout();
            Nav.NavigateTo("/login");
        }
    }
}