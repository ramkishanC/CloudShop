using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Interfaces;
using Web.UI.Models;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class MyOrders
    {
        [Inject] IOrderService OrderService { get; set; } = default!;
        [Inject] NavigationManager Nav { get; set; } = default!;

        private List<OrderDto> orders = new();
        private bool isLoading = true;

        protected override async Task OnInitializedAsync()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo("/login");
                return;
            }

            try
            {
                orders = await OrderService.GetMyOrdersAsync(UserState.CurrentUser);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading orders: {ex.Message}");
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}