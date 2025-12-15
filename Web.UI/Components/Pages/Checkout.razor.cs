using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Checkout
    {
        [Inject] protected IBasketService BasketService { get; set; } = default!;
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
                var basket = await BasketService.GetBasketAsync(userName);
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

                    AddressLine = model.Address,
                    Country = model.Country,
                    State = model.State,
                    ZipCode = model.ZipCode,

                    CardName = model.CardName,
                    CardNumber = model.CardNumber,
                    Expiration = model.Expiration,
                    CVV = model.CVV
                };

                var success = await BasketService.CheckoutAsync(dto);
                if (success)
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