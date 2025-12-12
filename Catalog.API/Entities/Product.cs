namespace Catalog.API.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageBase64 { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string Category { get; set; } = "General";

    }
}
