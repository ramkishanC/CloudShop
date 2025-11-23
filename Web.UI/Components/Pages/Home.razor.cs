using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models; // Ensure this matches your namespace

namespace Web.UI.Components.Pages
{
    public partial class Home
    {
        // 1. Dependency Injection (Converted from @inject)
        [Inject]
        protected HttpClient Http { get; set; } = default!;

        [Inject]
        protected NavigationManager Nav { get; set; } = default!;

        [Inject]
        protected NotificationService NotificationService { get; set; } = default!;

        // 2. State
        private List<Product>? products;

        // 3. Lifecycle
        protected override async Task OnInitializedAsync()
        {
            try
            {
                products = await Http.GetFromJsonAsync<List<Product>>("/api/products");
            }
            catch (Exception ex)
            {
                // Handle error (optional logging)
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }

        // 4. Methods
        private async Task AddToCart(Product product)
        {
            var userName = "ramki";
            ShoppingCart basket;

            // Fetch existing basket or create new
            try
            {
                basket = await Http.GetFromJsonAsync<ShoppingCart>($"/api/basket/{userName}")
                         ?? new ShoppingCart { UserName = userName };
            }
            catch
            {
                basket = new ShoppingCart { UserName = userName };
            }

            // Add logic
            var existing = basket.Items.FirstOrDefault(x => x.ProductId == product.Id.ToString());
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                basket.Items.Add(new ShoppingCartItem
                {
                    ProductId = product.Id.ToString(),
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            // Save back to Redis
            await Http.PostAsJsonAsync("/api/basket", basket);

            // Notify User
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Added to Cart",
                Detail = $"{product.Name} added!",
                Duration = 2000
            });
        }
    }
}