using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Components.Pages.Admin
{
    public partial class AdminOrders
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private List<OrderDto>? orders;

        protected override async Task OnInitializedAsync()
        {
            await LoadOrders();
        }

        private async Task LoadOrders()
        {
            try
            {
                orders = await Http.GetFromJsonAsync<List<OrderDto>>(ApiRoutes.Admin.GetAllOrders);
            }
            catch
            {
                orders = new List<OrderDto>();
            }
        }

        private BadgeStyle GetStatusColor(string status) => status switch
        {
            "Pending" => BadgeStyle.Warning,
            "Processing" => BadgeStyle.Info,
            "Shipped" => BadgeStyle.Primary,
            "Delivered" => BadgeStyle.Success,
            _ => BadgeStyle.Light
        };

        private async Task ChangeStatus(OrderDto order, string? newStatus)
        {
            if (string.IsNullOrEmpty(newStatus)) return;
            var response = await Http.PutAsJsonAsync(ApiRoutes.Admin.UpdateOrderStatus(order.Id), newStatus);

            if (response.IsSuccessStatusCode)
            {
                Notify.Notify(NotificationSeverity.Success, "Updated", $"Order marked as {newStatus}");
                order.Status = newStatus;
            }
            else
            {
                Notify.Notify(NotificationSeverity.Error, "Error", "Failed to update");
            }
        }
    }
}
