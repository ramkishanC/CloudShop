using Catalog.API.Data;
using Catalog.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly CatalogDbContext _context;

        public WishlistRepository(CatalogDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userName)
        {
            return await _context.Wishlist
                .Where(w => w.UserName == userName)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<WishlistItem?> GetItemAsync(string userName, Guid productId)
        {
            return await _context.Wishlist
                .FirstOrDefaultAsync(w => w.UserName == userName && w.ProductId == productId);
        }

        public async Task AddItemAsync(WishlistItem item)
        {
            await _context.Wishlist.AddAsync(item);
        }

        public Task DeleteItemAsync(WishlistItem item)
        {
            _context.Wishlist.Remove(item);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}