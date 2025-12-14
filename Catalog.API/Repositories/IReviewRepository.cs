using Catalog.API.Entities;

namespace Catalog.API.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetByProductIdAsync(Guid productId);
        Task<Review?> GetUserReviewForProductAsync(Guid userId, Guid productId);
        Task AddReviewAsync(Review review);
        Task DeleteReviewAsync(Review review);
        Task<bool> SaveChangesAsync();
        Task<Review?> GetReviewByIdAsync(Guid reviewId);
        Task UpdateReviewAsync(Review review);
    }
}