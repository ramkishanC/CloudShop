using Web.UI.Client;
using Web.UI.DTOs;
using Web.UI.Interfaces;
using Web.UI.Routes;

namespace Web.UI.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly ApiClient _apiClient;

        public WishlistService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<WishlistResponse>> GetUserWishlistAsync(string userName)
        {
            var url = ApiRoutes.Wishlist.Get(userName);
            var result = await _apiClient.GetAsync<List<WishlistResponse>>(url);
            return result ?? new List<WishlistResponse>();
        }

        public async Task<HashSet<Guid>> GetWishlistedProductIdsAsync(string userName)
        {
            var wishlist = await GetUserWishlistAsync(userName);
            return wishlist.Select(w => w.ProductId).ToHashSet();
        }

        public async Task<bool> AddToWishlistAsync(string userName, Guid productId)
        {
            var payload = new
            {
                UserName = userName,
                ProductId = productId,
                DesiredPrice = (decimal?)null,
                NotifyOnPriceDrop = false
            };

            var result = await _apiClient.PostAsync<object>(ApiRoutes.Wishlist.BaseRoute, payload);

            return result != null;
        }

        public async Task<bool> RemoveFromWishlistAsync(string userName, Guid productId)
        {
            var url = ApiRoutes.Wishlist.Remove(userName, productId);
            return await _apiClient.DeleteAsync(url);
        }
    }
}
