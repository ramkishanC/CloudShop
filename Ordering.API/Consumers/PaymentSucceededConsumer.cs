using BuildingBlocks.Messaging.Events;
using MassTransit;
using Ordering.API.Data;

namespace Ordering.API.Consumers
{
    public class PaymentSucceededConsumer : IConsumer<PaymentSucceededEvent>
    {
        private readonly OrderDbContext _dbContext;
        private readonly ILogger<PaymentSucceededConsumer> _logger;

        public PaymentSucceededConsumer(OrderDbContext dbContext, ILogger<PaymentSucceededConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentSucceededEvent> context)
        {
            var order = await _dbContext.Orders.FindAsync(context.Message.OrderId);
            if (order != null)
            {
                order.Status = "Paid"; // Update Status
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("Order {Id} marked as PAID.", context.Message.OrderId);
            }
        }
    }
}
