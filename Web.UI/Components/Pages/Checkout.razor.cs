using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Checkout
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private CheckoutViewModel model = new();
        private bool isProcessing = false;
        private decimal totalPrice = 0;
        private int cartCount = 0;

        protected override async Task OnInitializedAsync()
        {
            var userName = UserState.CurrentUser;

            try
            {
                var basket = await Http.GetFromJsonAsync<ShoppingCart>(ApiRoutes.Basket.GetByUserName(userName));
                if (basket != null)
                {
                    totalPrice = basket.TotalPrice;
                    cartCount = basket.Items.Sum(i => i.Quantity);
                }
            }
            catch { }

            model.EmailAddress = userName.Contains("@") ? userName : "";
        }

        private async Task HandleCheckout(CheckoutViewModel args)
        {
            isProcessing = true;
            try
            {
                var dto = new BasketCheckoutDto
                {
                    UserName = UserState.CurrentUser,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailAddress = model.EmailAddress,
                };

                var response = await Http.PostAsJsonAsync(ApiRoutes.Basket.Checkout, dto);

                if (response.IsSuccessStatusCode)
                {
                    Nav.NavigateTo("/order-confirmation");
                }
                else
                {
                    Notify.Notify(NotificationSeverity.Error, "Error", "Checkout failed.");
                }
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Error", $"Server error: {ex.Message}");
            }
            finally
            {
                isProcessing = false;
            }
        }
    }
}