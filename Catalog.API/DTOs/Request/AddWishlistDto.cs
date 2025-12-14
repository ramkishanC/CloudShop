namespace Catalog.API.DTOs.Request
{
    public class AddWishlistDto
    {
        public string UserName { get; set; }
        public Guid ProductId { get; set; }
        public decimal? DesiredPrice { get; set; }
        public bool NotifyOnPriceDrop { get; set; }
    }
}
