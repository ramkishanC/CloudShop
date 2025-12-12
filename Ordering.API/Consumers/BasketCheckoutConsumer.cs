using BuildingBlocks.Messaging.Events;
using MassTransit;
using Ordering.API.Data;
using Ordering.API.Entities;

namespace Ordering.API.Consumers
{
    public class BasketCheckoutConsumer : IConsumer<BasketCheckoutEvent>
    {
        private readonly OrderDbContext _context;
        private readonly ILogger<BasketCheckoutConsumer> _logger;
        public BasketCheckoutConsumer(OrderDbContext context, ILogger<BasketCheckoutConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            _logger.LogInformation("Received Checkout Event for: {User}", context.Message.UserName);

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserName = context.Message.UserName,
                TotalPrice = context.Message.TotalPrice,
                FirstName = context.Message.FirstName,
                LastName = context.Message.LastName,
                EmailAddress = context.Message.EmailAddress,
                Status = "Pending"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order created with ID: {Id}", order.Id);
        }
    }
}
