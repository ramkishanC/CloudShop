namespace Web.UI.DTOs
{
    public class WishlistResponse
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; } = string.Empty;
        public decimal? DesiredPrice { get; set; }
        public bool NotifyOnPriceDrop { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
