namespace Catalog.API.DTOs.Response
{
    public class WishlistResponseDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }
        public decimal? DesiredPrice { get; set; }
        public bool NotifyOnPriceDrop { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
