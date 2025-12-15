using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ordering.API.Data;
using Ordering.API.DTOs;
using Ordering.API.Entities;

namespace Ordering.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly OrderDbContext _context;
        public AdminController(OrderDbContext context) => _context = context;

        [HttpGet("stats")]
        public async Task<ActionResult<AdminStatsDto>> GetStats()
        {
            var orders = await _context.Orders.ToListAsync();

            var stats = new AdminStatsDto
            {
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(x => x.TotalPrice),
                // Group by date for the chart
                SalesData = orders.GroupBy(x => x.CreatedAt.Date)
                                  .Select(g => new DailySalesDto
                                  {
                                      Date = g.Key.ToString("MM-dd"),
                                      Revenue = g.Sum(x => x.TotalPrice)
                                  }).Take(7).ToList()
            };
            return Ok(stats);
        }

        [HttpGet("orders")]
        public async Task<ActionResult<IEnumerable<Order>>> GetAllOrders()
        {
            return await _context.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        [HttpPut("orders/{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
