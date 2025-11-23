using Microsoft.AspNetCore.Components;
using Web.UI.DTOs;
using Web.UI.Routes;

namespace Web.UI.Components.Pages.Admin
{
    public partial class Dashboard
    {
        [Inject]
        private HttpClient Http { get; set; } = default!;
        private AdminStatsDto? stats;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                stats = await Http.GetFromJsonAsync<AdminStatsDto>(ApiRoutes.Admin.Stats);
            }
            catch
            {
                stats = new AdminStatsDto();
            }
        }
    }
}