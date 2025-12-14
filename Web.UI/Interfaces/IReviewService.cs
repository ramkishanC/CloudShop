using Web.UI.DTOs;
using Web.UI.Models;

namespace Web.UI.Interfaces
{
    public interface IReviewService
    {
        Task<List<ReviewResponse>> GetReviewsAsync(Guid productId);
        Task<ReviewSummary> GetSummaryAsync(Guid productId);
        Task<bool> AddReviewAsync(CreateReviewRequest request);
    }
}