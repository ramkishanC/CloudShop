using Web.UI.DTOs;

namespace Web.UI.Interfaces
{
    public interface IWishlistService
    {
        Task<List<WishlistResponse>> GetUserWishlistAsync(string userName);
        Task<bool> AddToWishlistAsync(string userName, Guid productId);
        Task<bool> RemoveFromWishlistAsync(string userName, Guid productId);

        Task<HashSet<Guid>> GetWishlistedProductIdsAsync(string userName);
    }
}
