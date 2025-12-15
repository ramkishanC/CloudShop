using Web.UI.Models;

namespace Web.UI.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetMyOrdersAsync(string userName);
    }
}
