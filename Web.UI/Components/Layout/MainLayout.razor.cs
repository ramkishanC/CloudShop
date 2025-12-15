using Microsoft.AspNetCore.Components;
using Radzen.Blazor;
using Web.UI.Services;

namespace Web.UI.Components.Layout
{
    public partial class MainLayout
    {
        [Inject] NavigationManager Nav { get; set; } = default!;

        private bool sidebarExpanded = true;

        private void OnProfileClick(RadzenProfileMenuItem item)
        {
            // Check the 'Value' property we set in the Razor file
            if (item.Value == "Logout")
            {
                Logout();
            }
        }

        private void Logout()
        {
            UserState.Logout();
            Nav.NavigateTo("/login", forceLoad: true);
        }
    }
}