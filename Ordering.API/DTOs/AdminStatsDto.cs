namespace Ordering.API.DTOs
{
    public class AdminStatsDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public List<DailySalesDto> SalesData { get; set; } = new();
    }
}
