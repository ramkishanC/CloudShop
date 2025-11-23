namespace Web.UI.Models
{
    public class ShoppingCart
    {
        public string UserName { get; set; } = "om";
        public List<ShoppingCartItem> Items { get; set; } = new();
        public decimal TotalPrice => Items.Sum(x => x.Price * x.Quantity);
    }
}
