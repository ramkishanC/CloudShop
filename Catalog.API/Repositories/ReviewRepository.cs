using Catalog.API.Data;
using Catalog.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly CatalogDbContext _context;

        public ReviewRepository(CatalogDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetByProductIdAsync(Guid productId)
        {
            return await _context.Reviews
                .Where(r => r.ProductId == productId
                         && !r.IsDeleted
                         && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Review?> GetUserReviewForProductAsync(Guid userId, Guid productId)
        {
            return await _context.Reviews
               .FirstOrDefaultAsync(r => r.UserId == userId
                                      && r.ProductId == productId
                                      && !r.IsDeleted);
        }

        public async Task AddReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
        }

        public Task DeleteReviewAsync(Review review)
        {
            review.IsDeleted = true;
            review.DeletedAt = DateTime.UtcNow;
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Review?> GetReviewByIdAsync(Guid reviewId)
        {
            return await _context.Reviews.FindAsync(reviewId);
        }

        public Task UpdateReviewAsync(Review review)
        {
            _context.Reviews.Update(review);
            return Task.CompletedTask;
        }
    }
}