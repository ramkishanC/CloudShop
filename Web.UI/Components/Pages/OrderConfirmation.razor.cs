using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class OrderConfirmation : IDisposable
    {
        [Inject] protected IOrderService OrderService { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;

        private OrderDto? latestOrder;
        private System.Threading.Timer? timer;

        protected override async Task OnInitializedAsync()
        {
            await FetchLatestOrder();

            timer = new System.Threading.Timer(async _ =>
            {
                if (latestOrder?.Status == "Pending")
                {
                    await FetchLatestOrder();
                    await InvokeAsync(StateHasChanged);
                }
                else
                {
                    timer?.Dispose();
                }
            }, null, 1000, 1000);
        }

        private async Task FetchLatestOrder()
        {
            try
            {
                var userName = UserState.CurrentUser;

                var orders = await OrderService.GetMyOrdersAsync(userName);

                latestOrder = orders?.OrderByDescending(o => o.OrderDate).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching order: {ex.Message}");
            }
        }

        public void Dispose()
        {
            timer?.Dispose();
        }
    }
}