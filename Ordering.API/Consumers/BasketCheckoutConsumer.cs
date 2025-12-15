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
            var msg = context.Message;
            _logger.LogInformation("Processing Checkout for: {User}", msg.UserName);

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserName = msg.UserName,
                TotalPrice = msg.TotalPrice,

                FirstName = msg.FirstName,
                LastName = msg.LastName,
                EmailAddress = msg.EmailAddress,
                AddressLine = msg.AddressLine,
                Country = msg.Country,
                State = msg.State,
                ZipCode = msg.ZipCode,

                CardName = msg.CardName,
                CardNumber = msg.CardNumber,

                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in msg.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    OrderId = order.Id
                });
            }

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
