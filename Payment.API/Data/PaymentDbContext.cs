using MassTransit;
using Microsoft.EntityFrameworkCore;
using Payment.Entities;
using System.Collections.Generic;

namespace Payment.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

        public DbSet<PaymentRecord> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentRecord>()
                .Property(p => p.TotalPrice)
                .HasColumnType("decimal(18, 2)");
        }
    }
}
