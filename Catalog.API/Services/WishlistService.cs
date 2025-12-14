using AutoMapper;
using Catalog.API.DTOs;
using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;
using Catalog.API.Entities;
using Catalog.API.Repositories;

namespace Catalog.API.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepo;
        private readonly IProductRepository _productRepo; // Need this to fetch product details
        private readonly IMapper _mapper;

        public WishlistService(IWishlistRepository wishlistRepo, IProductRepository productRepo, IMapper mapper)
        {
            _wishlistRepo = wishlistRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WishlistResponseDto>> GetWishlistAsync(string userName)
        {
            var items = await _wishlistRepo.GetUserWishlistAsync(userName);
            return _mapper.Map<IEnumerable<WishlistResponseDto>>(items);
        }

        public async Task<WishlistResponseDto> AddToWishlistAsync(AddWishlistDto request)
        {
            // 1. Check if it's already there
            var existing = await _wishlistRepo.GetItemAsync(request.UserName, request.ProductId);
            if (existing != null) throw new InvalidOperationException("Item already in wishlist");

            // 2. Fetch the Product Source (to get ImageBase64, Name, Price)
            var product = await _productRepo.GetProductByIdAsync(request.ProductId);
            if (product == null) throw new KeyNotFoundException("Product not found");

            // 3. Map: Product -> WishlistItem 
            var wishlistItem = _mapper.Map<WishlistItem>(product);

            // 4. Map: Request DTO -> WishlistItem 
            _mapper.Map(request, wishlistItem);

            // 5. Final Setup
            wishlistItem.Id = Guid.NewGuid();
            wishlistItem.CreatedAt = DateTime.UtcNow;

            await _wishlistRepo.AddItemAsync(wishlistItem);
            await _wishlistRepo.SaveChangesAsync();

            // 🚀 NEW: Map and return the resulting DTO
            return _mapper.Map<WishlistResponseDto>(wishlistItem);
        }

        public async Task RemoveFromWishlistAsync(string userName, Guid productId)
        {
            var item = await _wishlistRepo.GetItemAsync(userName, productId);
            if (item == null) throw new KeyNotFoundException("Wishlist item not found");

            await _wishlistRepo.DeleteItemAsync(item);
            await _wishlistRepo.SaveChangesAsync();
        }
    }
}