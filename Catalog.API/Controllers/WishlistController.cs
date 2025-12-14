using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;
using Catalog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _service;

        public WishlistController(IWishlistService service)
        {
            _service = service;
        }

        [HttpGet("{userName}")]
        public async Task<ActionResult<IEnumerable<WishlistResponseDto>>> GetWishlist(string userName)
        {
            var result = await _service.GetWishlistAsync(userName);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddToWishlist([FromBody] AddWishlistDto dto)
        {
            try
            {
                var result = await _service.AddToWishlistAsync(dto);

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

        [HttpDelete("{userName}/{productId}")]
        public async Task<IActionResult> RemoveFromWishlist(string userName, Guid productId)
        {
            try
            {
                await _service.RemoveFromWishlistAsync(userName, productId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
