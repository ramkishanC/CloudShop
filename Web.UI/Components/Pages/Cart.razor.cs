using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Cart
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;

        private ShoppingCart? basket;

        protected override async Task OnInitializedAsync()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            try
            {
                var url = ApiRoutes.Basket.GetByUserName(UserState.CurrentUser);
                basket = await Http.GetFromJsonAsync<ShoppingCart>(url);
            }
            catch
            {
                basket = new ShoppingCart { UserName = UserState.CurrentUser };
            }
        }
    }
}