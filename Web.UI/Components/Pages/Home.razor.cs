using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Client;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Home
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected ApiClient ApiClient { get; set; } = default!; // Need this for categories
        [Inject] protected NavigationManager Nav { get; set; } = default!;
        [Inject] protected NotificationService NotificationService { get; set; } = default!;
        [Inject] protected IBasketService BasketService { get; set; } = default!;
        [Inject] protected IWishlistService WishlistService { get; set; } = default!;

        private List<Product>? products;
        private List<string>? categories; // Store categories
        private HashSet<Guid> wishlistedIds = new();

        // Bind directly to Query Parameter
        [SupplyParameterFromQuery(Name = "category")]
        public string? CategoryFilter { get; set; }

        protected override async Task OnInitializedAsync()
        {
            // 1. Load Categories
            await LoadCategories();

            // 2. Load Products (filtered by the query param automatically)
            await LoadProducts();

            if (UserState.IsLoggedIn)
            {
                await LoadWishlistIds();
            }
        }

        // Handle URL changes (back/forward button)
        protected override async Task OnParametersSetAsync()
        {
            await LoadProducts();
        }

        private async Task LoadCategories()
        {
            try
            {
                categories = await ApiClient.GetAsync<List<string>>(ApiRoutes.Products.GetCategories);
            }
            catch
            {
                categories = new List<string>();
            }
        }

        // Updates URL and reloads products
        private void SelectCategory(string? category)
        {
            CategoryFilter = category;

            if (string.IsNullOrEmpty(category))
                Nav.NavigateTo("/");
            else
                Nav.NavigateTo($"/?category={category}");
        }

        private async Task LoadProducts()
        {
            try
            {
                string url = ApiRoutes.Products.GetAll;
                if (!string.IsNullOrEmpty(CategoryFilter))
                {
                    url = $"{ApiRoutes.Products.GetAll}?category={CategoryFilter}";
                }

                products = await Http.GetFromJsonAsync<List<Product>>(url) ?? new List<Product>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
                products = new List<Product>();
            }
        }

        // ... Keep existing AddToCart, ToggleWishlist, etc. methods ...
        private bool IsWishlisted(Guid productId) => wishlistedIds.Contains(productId);

        private async Task LoadWishlistIds() { /* ... existing code ... */ }
        private async Task ToggleWishlist(Product product) { /* ... existing code ... */ }
        private async Task AddToCart(Product product) { /* ... existing code ... */ }
    }
}