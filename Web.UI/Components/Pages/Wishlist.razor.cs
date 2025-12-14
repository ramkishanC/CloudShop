using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.DTOs;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Wishlist
    {
        [Inject] protected IWishlistService WishlistService { get; set; } = default!;
        [Inject] protected IBasketService BasketService { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private List<WishlistResponse> wishlistItems = new();
        private bool isLoading = true;

        protected override async Task OnInitializedAsync()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }
            await LoadWishlist();
        }

        private async Task LoadWishlist()
        {
            isLoading = true;
            try
            {
                wishlistItems = await WishlistService.GetUserWishlistAsync(UserState.CurrentUser);
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Load Failed", $"Could not load wishlist: {ex.Message}");
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task RemoveFromWishlist(WishlistResponse item)
        {
            try
            {
                bool success = await WishlistService.RemoveFromWishlistAsync(UserState.CurrentUser, item.ProductId);

                if (success)
                {
                    wishlistItems.Remove(item);
                    Notify.Notify(NotificationSeverity.Info, "Removed", $"'{item.ProductName}' removed from wishlist.");
                }
                else
                {
                    Notify.Notify(NotificationSeverity.Error, "Error", "Could not remove item from API.");
                }
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Error", $"Could not remove item: {ex.Message}");
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }

        private async Task AddToCart(Guid productId, string productName, decimal price)
        {
            if (!UserState.IsLoggedIn)
            {
                Notify.Notify(NotificationSeverity.Warning, "Login Required", "Please log in to add items to your cart.");
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            try
            {
                await BasketService.AddProductToBasketAsync(
                    UserState.CurrentUser,
                    productId,
                    productName,
                    price,
                    1
                );

                var itemToRemove = wishlistItems.FirstOrDefault(i => i.ProductId == productId);
                if (itemToRemove != null)
                {
                    await RemoveFromWishlist(itemToRemove);
                }

                Notify.Notify(NotificationSeverity.Success, "Added to Cart!", $"'{productName}' is now in your cart.");
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Error", $"Failed to add item to cart: {ex.Message}");
            }
        }
    }
}