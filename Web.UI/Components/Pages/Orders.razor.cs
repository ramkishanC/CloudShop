using Microsoft.AspNetCore.Components;
using Web.UI.Models;
using Web.UI.Routes;   // For ApiRoutes & PageRoutes
using Web.UI.Services; // For UserState

namespace Web.UI.Components.Pages
{
    public partial class Orders
    {
        [Inject]
        protected HttpClient Http { get; set; } = default!;

        [Inject]
        protected NavigationManager Nav { get; set; } = default!;

        private List<OrderDto>? orders;

        protected override async Task OnInitializedAsync()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            try
            {
                var url = ApiRoutes.Orders.GetByUserName(UserState.CurrentUser);

                orders = await Http.GetFromJsonAsync<List<OrderDto>>(url);
            }
            catch
            {
                orders = new List<OrderDto>();
            }
        }
    }
}