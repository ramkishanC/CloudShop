using Catalog.API.Entities;

namespace Catalog.API.Repositories
{
    public interface IWishlistRepository
    {
        Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userName);
        Task<WishlistItem?> GetItemAsync(string userName, Guid productId);
        Task AddItemAsync(WishlistItem item);
        Task DeleteItemAsync(WishlistItem item);
        Task<bool> SaveChangesAsync();
    }
}