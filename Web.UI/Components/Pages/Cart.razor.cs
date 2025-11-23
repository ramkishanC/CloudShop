using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models; // Ensure this matches your namespace

namespace Web.UI.Components.Pages
{
    public partial class Cart
    {
        // 1. Dependency Injection
        [Inject]
        protected HttpClient Http { get; set; } = default!;

        [Inject]
        protected NavigationManager Nav { get; set; } = default!;

        [Inject]
        protected NotificationService NotificationService { get; set; } = default!;

        // 2. State
        private ShoppingCart? basket;
        private string userName = "ramki";

        // 3. Lifecycle
        protected override async Task OnInitializedAsync()
        {
            try
            {
                basket = await Http.GetFromJsonAsync<ShoppingCart>($"/api/basket/{userName}");
            }
            catch
            {
                basket = new ShoppingCart { UserName = userName };
            }
        }

        // 4. Methods
        private async Task Checkout()
        {
            // Create the checkout request DTO
            var checkoutDto = new BasketCheckoutDto
            {
                UserName = userName,
                FirstName = "Ram",
                LastName = "Ki",
                EmailAddress = "ram@demo.com"
            };

            // Call the API (Triggers RabbitMQ)
            var response = await Http.PostAsJsonAsync("/api/basket/checkout", checkoutDto);

            if (response.IsSuccessStatusCode)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Success,
                    Summary = "Order Placed!",
                    Detail = "Check your email."
                });

                // Clear local UI state
                basket = new ShoppingCart { UserName = userName };

                // Redirect home after delay
                await Task.Delay(2000);
                Nav.NavigateTo("/");
            }
        }
    }
}