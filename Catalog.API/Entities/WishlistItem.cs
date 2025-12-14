namespace Catalog.API.Entities
{
    public class WishlistItem
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public Guid ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; } = string.Empty;

        public decimal? DesiredPrice { get; set; }
        public bool NotifyOnPriceDrop { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
