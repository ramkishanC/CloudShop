using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Home
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;
        [Inject] protected NotificationService NotificationService { get; set; } = default!;
        [Inject] protected IBasketService BasketService { get; set; } = default!;
        [Inject] protected IWishlistService WishlistService { get; set; } = default!;

        private List<Product>? products;

        private HashSet<Guid> wishlistedIds = new();

        [SupplyParameterFromQuery(Name = "category")]
        public string? CategoryFilter { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await LoadProducts();

            if (UserState.IsLoggedIn)
            {
                await LoadWishlistIds();
            }
        }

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

        private bool IsWishlisted(Guid productId) => wishlistedIds.Contains(productId);

        private async Task LoadWishlistIds()
        {
            try
            {
                wishlistedIds = await WishlistService.GetWishlistedProductIdsAsync(UserState.CurrentUser);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load wishlist: {ex.Message}");
            }
        }

        private async Task ToggleWishlist(Product product)
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            try
            {
                if (IsWishlisted(product.Id))
                {
                    bool success = await WishlistService.RemoveFromWishlistAsync(UserState.CurrentUser, product.Id);
                    if (success)
                    {
                        wishlistedIds.Remove(product.Id);
                        NotificationService.Notify(NotificationSeverity.Info, "Wishlist", $"Removed '{product.Name}'");
                    }
                }
                else
                {
                    bool success = await WishlistService.AddToWishlistAsync(UserState.CurrentUser, product.Id);
                    if (success)
                    {
                        wishlistedIds.Add(product.Id);
                        NotificationService.Notify(NotificationSeverity.Success, "Wishlist", $"Added '{product.Name}' ❤️");
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(NotificationSeverity.Error, "Error", $"Wishlist update failed: {ex.Message}");
            }
            StateHasChanged();
        }

        private async Task AddToCart(Product product)
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            try
            {
                // ✅ REFACTORED: Use BasketService
                await BasketService.AddProductToBasketAsync(
                    UserState.CurrentUser,
                    product.Id,
                    product.Name,
                    product.Price,
                    1
                );

                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Success,
                    Summary = "Added to Cart",
                    Detail = $"{product.Name} added!",
                    Duration = 2000
                });
            }
            catch (Exception ex)
            {
                NotificationService.Notify(NotificationSeverity.Error, "Error", "Failed to add to cart.");
                Console.WriteLine(ex.Message);
            }
        }
    }
}