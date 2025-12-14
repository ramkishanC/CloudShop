using AutoMapper;
using Catalog.API.DTOs;
using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;
using Catalog.API.Entities;
using Catalog.API.Repositories;

namespace Catalog.API.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public ReviewService(IReviewRepository repo, IProductRepository productRepo, IMapper mapper)
        {
            _repo = repo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByProductAsync(Guid productId)
        {
            var allReviews = await _repo.GetByProductIdAsync(productId);

            var userReviews = allReviews.Where(r => r.ParentReviewId == null).ToList();
            var sellerReplies = allReviews.Where(r => r.ParentReviewId != null).ToList();

            var responseList = new List<ReviewResponseDto>();

            foreach (var review in userReviews)
            {
                var dto = _mapper.Map<ReviewResponseDto>(review);

                var reply = sellerReplies.FirstOrDefault(r => r.ParentReviewId == review.Id);
                if (reply != null)
                {
                    dto.SellerReply = _mapper.Map<ReviewResponseDto>(reply);
                }

                responseList.Add(dto);
            }

            return responseList;
        }

        public async Task<ReviewResponseDto> AddReviewAsync(CreateReviewDto dto)
        {
            if (dto.IsSellerReply)
            {
                if (dto.ParentReviewId == null)
                    throw new ArgumentException("Seller reply must have a ParentReviewId");

            }
            else
            {
                var existing = await _repo.GetUserReviewForProductAsync(dto.UserId, dto.ProductId);
                if (existing != null)
                    throw new InvalidOperationException("You have already reviewed this product.");
            }

            var review = _mapper.Map<Review>(dto);
            review.Id = Guid.NewGuid();
            review.CreatedAt = DateTime.UtcNow;
            review.IsApproved = true;

            if (dto.IsSellerReply) review.Rating = 0;

            await _repo.AddReviewAsync(review);
            await _repo.SaveChangesAsync();

            return _mapper.Map<ReviewResponseDto>(review);
        }

        public async Task<ReviewSummaryDto> GetReviewSummaryAsync(Guid productId)
        {
            var allReviews = await _repo.GetByProductIdAsync(productId);
            var userReviews = allReviews.Where(r => r.ParentReviewId == null && r.Rating > 0).ToList();

            if (!userReviews.Any())
                return new ReviewSummaryDto { AverageRating = 0, TotalReviews = 0 };

            return new ReviewSummaryDto
            {
                AverageRating = Math.Round(userReviews.Average(r => r.Rating), 1),
                TotalReviews = userReviews.Count(),
                FiveStarCount = userReviews.Count(r => r.Rating == 5),
                OneStarCount = userReviews.Count(r => r.Rating == 1)
            };
        }

        public async Task UpdateReviewAsync(UpdateReviewDto dto)
        {
            var review = await _repo.GetReviewByIdAsync(dto.ReviewId);

            if (review == null || review.IsDeleted)
                throw new KeyNotFoundException("Review not found.");

            if (review.UserId != dto.UserId)
                throw new UnauthorizedAccessException("You can only edit your own reviews.");

            review.Rating = dto.Rating;
            review.Title = dto.Title;
            review.Comment = dto.Comment;

            review.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateReviewAsync(review);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteReviewAsync(Guid userId, Guid reviewId)
        {
            var review = await _repo.GetReviewByIdAsync(reviewId);

            if (review == null || review.IsDeleted)
                throw new KeyNotFoundException("Review not found.");

            if (review.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own reviews.");

            await _repo.DeleteReviewAsync(review);
            await _repo.SaveChangesAsync();
        }
    }
}