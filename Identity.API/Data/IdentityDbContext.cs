using Identity.API.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Identity.API.Data
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
