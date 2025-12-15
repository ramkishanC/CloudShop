using Web.UI.Models;

namespace Web.UI.Interfaces
{
    public interface IBasketService
    {
        Task<ShoppingCart> GetBasketAsync(string userName);
        Task<ShoppingCart> UpdateBasketAsync(ShoppingCart basket);
        Task DeleteBasketAsync(string userName);
        Task<bool> CheckoutAsync(BasketCheckoutDto checkoutDto);
        Task AddProductToBasketAsync(string userName, Guid productId, string productName, decimal price, int quantity = 1);
    }
}
