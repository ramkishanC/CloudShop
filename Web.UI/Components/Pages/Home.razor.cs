using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Home
    {
        [Inject]
        protected HttpClient Http { get; set; } = default!;

        [Inject]
        protected NavigationManager Nav { get; set; } = default!;

        [Inject]
        protected NotificationService NotificationService { get; set; } = default!;

        private List<Product>? products;

        [SupplyParameterFromQuery(Name = "category")]
        public string? CategoryFilter { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            await LoadProducts();
        }

        private async Task LoadProducts()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            try
            {
                string url = ApiRoutes.Products.GetAll;

                if (!string.IsNullOrEmpty(CategoryFilter))
                {
                    url = $"{ApiRoutes.Products.GetAll}?category={CategoryFilter}";
                }

                products = await Http.GetFromJsonAsync<List<Product>>(url);

                if (products == null)
                {
                    products = new List<Product>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
                products = new List<Product>();
            }
        }

        private async Task AddToCart(Product product)
        {
            var userName = UserState.CurrentUser;
            ShoppingCart basket;

            try
            {
                var url = ApiRoutes.Basket.GetByUserName(userName);
                basket = await Http.GetFromJsonAsync<ShoppingCart>(url)
                             ?? new ShoppingCart { UserName = userName };
            }
            catch
            {
                basket = new ShoppingCart { UserName = userName };
            }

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

            await Http.PostAsJsonAsync(ApiRoutes.Basket.BaseRoute, basket);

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