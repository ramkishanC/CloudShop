namespace Web.UI.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string ImageBase64 { get; set; } = "";
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string Category { get; set; }
    }
}
