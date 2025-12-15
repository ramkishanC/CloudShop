using Web.UI.Client;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Services
{
    public class BasketService : IBasketService
    {
        private readonly ApiClient _apiClient;

        public BasketService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<ShoppingCart> GetBasketAsync(string userName)
        {
            var url = ApiRoutes.Basket.GetByUserName(userName);
            var basket = await _apiClient.GetAsync<ShoppingCart>(url);

            return basket ?? new ShoppingCart { UserName = userName };
        }

        public async Task<ShoppingCart> UpdateBasketAsync(ShoppingCart basket)
        {
            var url = ApiRoutes.Basket.BaseRoute;
            var result = await _apiClient.PostAsync<ShoppingCart>(url, basket);
            return result ?? basket;
        }

        public async Task DeleteBasketAsync(string userName)
        {
            var url = ApiRoutes.Basket.GetByUserName(userName);
            await _apiClient.DeleteAsync(url);
        }

        public async Task<bool> CheckoutAsync(BasketCheckoutDto checkoutDto)
        {
            var url = ApiRoutes.Basket.Checkout;
            return await _apiClient.PostAsync(url, checkoutDto);
        }

        public async Task AddProductToBasketAsync(string userName, Guid productId, string productName, decimal price, int quantity = 1)
        {
            var basket = await GetBasketAsync(userName);

            var existingItem = basket.Items.FirstOrDefault(x => x.ProductId == productId.ToString());

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                basket.Items.Add(new ShoppingCartItem
                {
                    ProductId = productId.ToString(),
                    ProductName = productName,
                    Price = price,
                    Quantity = quantity
                });
            }

            await UpdateBasketAsync(basket);
        }
    }
}
