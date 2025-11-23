using Microsoft.EntityFrameworkCore;
using Ordering.API.Entities;

namespace Ordering.API.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
            
        }
        public DbSet<Order> Orders { get; set; }
    }
}
