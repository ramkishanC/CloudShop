namespace Catalog.API.DTOs
{
    public class BulkUpdateDto
    {
        public List<Guid> ProductIds { get; set; } = new();
        public decimal? NewPrice { get; set; }
        public decimal? NewDiscount { get; set; }
        public int? NewStock { get; set; }
    }
}
