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

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderDetailsDto>> GetOrderById(Guid id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            var result = new OrderDetailsDto
            {
                Id = order.Id,
                UserName = order.UserName,
                TotalPrice = order.TotalPrice,
                OrderDate = order.CreatedAt,
                Status = order.Status,
                FirstName = order.FirstName,
                LastName = order.LastName,
                EmailAddress = order.EmailAddress,
                AddressLine = order.AddressLine,
                Country = order.Country,
                State = order.State,
                ZipCode = order.ZipCode,
                Items = order.OrderItems.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            return Ok(result);
        }
    }
}
