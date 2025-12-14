using Catalog.API.DTOs;
using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;

namespace Catalog.API.Services
{
    public interface IWishlistService
    {
        Task<IEnumerable<WishlistResponseDto>> GetWishlistAsync(string userName);
        Task<WishlistResponseDto> AddToWishlistAsync(AddWishlistDto request);
        Task RemoveFromWishlistAsync(string userName, Guid productId);
    }
}