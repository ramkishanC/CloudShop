using Microsoft.AspNetCore.Components;
using Radzen;
using Radzen.Blazor;
using Web.UI.DTOs;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Components.Pages.Admin
{
    public partial class Products
    {
        [Inject] HttpClient Http { get; set; } = default!;
        [Inject] NotificationService Notify { get; set; } = default!;
        [Inject] protected DialogService DialogService { get; set; } = default!;

        RadzenDataGrid<Product> grid = default!;
        IList<Product>? products;
        IList<Product> selectedProducts = new List<Product>(); // Initialize to avoid null error

        decimal? bulkDiscount;
        decimal? bulkPrice;

        protected override async Task OnInitializedAsync()
        {
            await LoadProducts();
        }

        async Task LoadProducts()
        {
            try
            {
                products = await Http.GetFromJsonAsync<List<Product>>(ApiRoutes.Products.GetAll);
            }
            catch { products = new List<Product>(); }
        }

        // --- CRUD ---
        async Task EditRow(Product product) => await grid.EditRow(product);
        async Task SaveRow(Product product) => await grid.UpdateRow(product);
        void CancelEdit(Product product) => grid.CancelEditRow(product);

        async Task OnUpdateRow(Product product)
        {
            // 1. Optimistic Update (Already happened in UI)
            // 2. Call API
            var response = await Http.PutAsJsonAsync($"{ApiRoutes.Admin.UpdateProduct}/{product.Id}", product);

            if (response.IsSuccessStatusCode)
                Notify.Notify(NotificationSeverity.Success, "Saved", "Product updated successfully.");
            else
                Notify.Notify(NotificationSeverity.Error, "Error", "Failed to save product.");
        }

        async Task DeleteRow(Product product)
        {
            // UI Removal
            if (selectedProducts.Contains(product)) selectedProducts.Remove(product);
            products?.Remove(product);
            await grid.Reload();

            // API Call
            await Http.DeleteAsync($"{ApiRoutes.Admin.UpdateProduct}/{product.Id}");
            Notify.Notify(NotificationSeverity.Warning, "Deleted", "Product removed.");
        }

        // --- BULK ---
        async Task ApplyBulkUpdate()
        {
            if (!selectedProducts.Any()) return;

            var dto = new BulkUpdateDto
            {
                ProductIds = selectedProducts.Select(p => p.Id).ToList(),
                NewDiscount = bulkDiscount,
                NewPrice = bulkPrice
            };

            var response = await Http.PostAsJsonAsync(ApiRoutes.Admin.BulkUpdate, dto);

            if (response.IsSuccessStatusCode)
            {
                Notify.Notify(NotificationSeverity.Success, "Bulk Update", $"{selectedProducts.Count} products updated!");
                await LoadProducts(); // Refresh data from server
                selectedProducts.Clear(); // Clear selection
                bulkDiscount = null;
                bulkPrice = null;
            }
        }

        async Task OpenAddProductDialog()
        {
            var result = await DialogService.OpenAsync<AddProductDialog>("Add New Product",
               new Dictionary<string, object>(),
               new DialogOptions() { Width = "700px", Height = "auto", Resizable = true, Draggable = true });

            if (result == true)
            {
                await LoadProducts();
                Notify.Notify(NotificationSeverity.Success, "Success", "New product added to catalog!");
            }
        }
    }
}