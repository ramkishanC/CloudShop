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
        [Inject] protected NotificationService NotificationService { get; set; } = default!;

        private ShoppingCart? basket;
        private BasketCheckoutDto checkoutDto = new();
        private bool isCheckingOut = false;

        protected override async Task OnInitializedAsync()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            checkoutDto.UserName = UserState.CurrentUser;
            checkoutDto.EmailAddress = UserState.CurrentUser;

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

        private async Task Checkout()
        {
            if (string.IsNullOrWhiteSpace(checkoutDto.FirstName) || string.IsNullOrWhiteSpace(checkoutDto.LastName))
            {
                NotificationService.Notify(NotificationSeverity.Warning, "Missing Info", "Please enter First and Last Name.");
                return;
            }

            isCheckingOut = true;

            try
            {
                checkoutDto.UserName = UserState.CurrentUser;
                checkoutDto.EmailAddress = UserState.CurrentUser;

                var response = await Http.PostAsJsonAsync(ApiRoutes.Basket.Checkout, checkoutDto);

                if (response.IsSuccessStatusCode)
                {
                    NotificationService.Notify(new NotificationMessage
                    {
                        Severity = NotificationSeverity.Success,
                        Summary = "Order Placed!",
                        Detail = "Your order has been sent for processing."
                    });

                    basket = new ShoppingCart { UserName = UserState.CurrentUser };

                    await Task.Delay(2000);
                    Nav.NavigateTo(PageRoutes.Home);
                }
                else
                {
                    NotificationService.Notify(NotificationSeverity.Error, "Error", "Failed to place order. Please try again.");
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(NotificationSeverity.Error, "Error", "An unexpected error occurred.");
            }
            finally
            {
                isCheckingOut = false;
            }
        }
    }
}