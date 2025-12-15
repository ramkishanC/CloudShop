using Web.UI.Client;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApiClient _apiClient;

        public OrderService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<OrderDto>> GetMyOrdersAsync(string userName)
        {
            var url = $"{ApiRoutes.Orders.BaseRoute}/{userName}";

            return await _apiClient.GetAsync<List<OrderDto>>(url) ?? new List<OrderDto>();
        }
    }
}
