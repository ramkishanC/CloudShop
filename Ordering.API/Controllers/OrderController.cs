using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ordering.API.Data;
using Ordering.API.DTOs;

namespace Ordering.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderDbContext _context;

        public OrderController(OrderDbContext context)
        {
            _context = context;
        }

        [HttpGet("{userName}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByUserName(string userName)
        {
            var orders = await _context.Orders
                                       .Where(o => o.UserName == userName)
                                       .OrderByDescending(o => o.CreatedAt)
                                       .ToListAsync();

            var orderDtos = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserName = o.UserName,
                TotalPrice = o.TotalPrice,

                OrderDate = o.CreatedAt,

                FirstName = o.FirstName,
                LastName = o.LastName,
                EmailAddress = o.EmailAddress,
                Status = o.Status
            });

            return Ok(orderDtos);
        }
    }
}
