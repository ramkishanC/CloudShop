using BuildingBlocks.Messaging.Events;
using MassTransit;
using Ordering.API.Data;

namespace Ordering.API.Consumers
{
    public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
    {
        private readonly OrderDbContext _dbContext;
        private readonly ILogger<PaymentFailedConsumer> _logger;

        public PaymentFailedConsumer(OrderDbContext dbContext, ILogger<PaymentFailedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
        {
            var order = await _dbContext.Orders.FindAsync(context.Message.OrderId);
            if (order != null)
            {
                order.Status = "Cancelled";
                await _dbContext.SaveChangesAsync();
                _logger.LogWarning("Order {Id} Cancelled. Reason: {Reason}", context.Message.OrderId, context.Message.Reason);
            }
        }
    }
}
