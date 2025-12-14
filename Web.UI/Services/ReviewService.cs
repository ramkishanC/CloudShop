using Web.UI.Client;
using Web.UI.DTOs;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApiClient _apiClient;

        public ReviewService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<ReviewResponse>> GetReviewsAsync(Guid productId)
        {
            var url = ApiRoutes.Reviews.Get(productId);
            return await _apiClient.GetAsync<List<ReviewResponse>>(url) ?? new();
        }

        public async Task<ReviewSummary> GetSummaryAsync(Guid productId)
        {
            var url = ApiRoutes.Reviews.GetSummary(productId);
            return await _apiClient.GetAsync<ReviewSummary>(url) ?? new ReviewSummary();
        }

        public async Task<bool> AddReviewAsync(CreateReviewRequest request)
        {
            var result = await _apiClient.PostAsync<object>(ApiRoutes.Reviews.BaseRoute, request);
            return result != null;
        }
    }
}