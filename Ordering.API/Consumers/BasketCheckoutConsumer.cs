using BuildingBlocks.Messaging.Events;
using MassTransit;
using MassTransit.Transports;
using Ordering.API.Data;
using Ordering.API.Entities;

namespace Ordering.API.Consumers
{
    public class BasketCheckoutConsumer : IConsumer<BasketCheckoutEvent>
    {
        private readonly OrderDbContext _context;
        private readonly ILogger<BasketCheckoutConsumer> _logger;
        private readonly IPublishEndpoint _publishEndpoint;
        public BasketCheckoutConsumer(OrderDbContext context, ILogger<BasketCheckoutConsumer> logger, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _logger = logger;
            _publishEndpoint = publishEndpoint;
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

            await _publishEndpoint.Publish(new OrderCreatedEvent
            {
                OrderId = order.Id,
                UserName = order.UserName,
                TotalPrice = order.TotalPrice
            });

            _logger.LogInformation("Order created with ID: {Id}", order.Id);
        }
    }
}
