using Catalog.API.DTOs;
using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;

namespace Catalog.API.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewResponseDto>> GetReviewsByProductAsync(Guid productId);
        Task<ReviewSummaryDto> GetReviewSummaryAsync(Guid productId);
        Task<ReviewResponseDto> AddReviewAsync(CreateReviewDto dto);
        Task UpdateReviewAsync(UpdateReviewDto dto);
        Task DeleteReviewAsync(Guid userId, Guid reviewId);
    }
}