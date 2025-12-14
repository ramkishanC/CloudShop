namespace Catalog.API.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string ImageBase64 { get; set; }
        public string Category { get; set; }
        public decimal Discount { get; set; }
    }
}
