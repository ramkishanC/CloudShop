using Catalog.API.DTOs;
using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;
using Catalog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _service;

        public ReviewsController(IReviewService service)
        {
            _service = service;
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviews(Guid productId)
        {
            var result = await _service.GetReviewsByProductAsync(productId);
            return Ok(result);
        }

        [HttpGet("summary/{productId}")]
        public async Task<ActionResult<ReviewSummaryDto>> GetSummary(Guid productId)
        {
            var result = await _service.GetReviewSummaryAsync(productId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
        {
            try
            {
                var result = await _service.AddReviewAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateReview([FromBody] UpdateReviewDto dto)
        {
            try
            {
                await _service.UpdateReviewAsync(dto);
                return NoContent(); 
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Review not found.");
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> DeleteReview(Guid reviewId, [FromQuery] Guid userId)
        {
            // Note: In a real app with Auth, 'userId' would come from the JWT Token (User.Claims), not a Query Param.
            try
            {
                await _service.DeleteReviewAsync(userId, reviewId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
