using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Messaging.Events
{
    // Published by Ordering API, Consumed by Payment API
    public record OrderCreatedEvent
    {
        public Guid OrderId { get; set; }
        public string UserName { get; set; }
        public decimal TotalPrice { get; set; }
    }

    // Published by Payment API, Consumed by Ordering API
    public record PaymentSucceededEvent
    {
        public Guid OrderId { get; set; }
        public string TransactionId { get; set; }
    }

    // Published by Payment API, Consumed by Ordering API
    public record PaymentFailedEvent
    {
        public Guid OrderId { get; set; }
        public string Reason { get; set; }
    }
}
