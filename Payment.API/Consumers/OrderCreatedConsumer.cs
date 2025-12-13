using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Payment.Data;
using Payment.Entities;

namespace Payment.Consumers
{
    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly PaymentDbContext _dbContext;

        public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger, IPublishEndpoint publishEndpoint, PaymentDbContext dbContext)
        {
            _logger = logger;
            _publishEndpoint = publishEndpoint;
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            _logger.LogInformation($"Processing payment for Order: {context.Message.OrderId}");

            var exists = await _dbContext.Payments.AnyAsync(p => p.OrderId == context.Message.OrderId);
            if (exists)
            {
                _logger.LogWarning($"Payment for Order {context.Message.OrderId} already processed. Skipping.");
                return;
            }

            //  Mock Processing Logic
            await Task.Delay(2000);
            bool paymentSuccess = context.Message.TotalPrice < 10000;
            string transactionId = Guid.NewGuid().ToString();

            // Save Record to DB
            var paymentRecord = new PaymentRecord
            {
                Id = Guid.NewGuid(),
                OrderId = context.Message.OrderId,
                UserName = context.Message.UserName,
                TotalPrice = context.Message.TotalPrice,
                TransactionId = paymentSuccess ? transactionId : string.Empty,
                Status = paymentSuccess ? "Success" : "Failed",
                ProcessedAt = DateTime.UtcNow
            };

            _dbContext.Payments.Add(paymentRecord);
            await _dbContext.SaveChangesAsync();

            // Publish Event
            if (paymentSuccess)
            {
                _logger.LogInformation("Payment Successful! Publishing Event...");
                await _publishEndpoint.Publish(new PaymentSucceededEvent
                {
                    OrderId = context.Message.OrderId,
                    TransactionId = transactionId
                });
            }
            else
            {
                _logger.LogError("Payment Failed! Publishing Event...");
                await _publishEndpoint.Publish(new PaymentFailedEvent
                {
                    OrderId = context.Message.OrderId,
                    Reason = "Credit Limit Exceeded"
                });
            }
        }
    }
}
