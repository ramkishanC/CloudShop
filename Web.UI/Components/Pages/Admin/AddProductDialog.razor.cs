using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Components.Pages.Admin
{
    public partial class AddProductDialog
    {
        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected DialogService DialogService { get; set; } = default!;
        [Inject] protected NotificationService Notify { get; set; } = default!;

        private Product newProduct = new Product();
        private bool isLoading = false;

        // Ensure this method signature matches the lambda in the razor file
        private async Task OnSubmit(Product product)
        {
            isLoading = true;
            try
            {
                // We send 'newProduct' (or the 'product' arg, they are the same reference)
                var response = await Http.PostAsJsonAsync(ApiRoutes.Admin.CreateProduct, newProduct);

                if (response.IsSuccessStatusCode)
                {
                    // Close dialog and return 'true' to signal success
                    DialogService.Close(true);
                }
                else
                {
                    Notify.Notify(NotificationSeverity.Error, "Error", "Failed to create product.");
                }
            }
            catch
            {
                Notify.Notify(NotificationSeverity.Error, "Error", "Server connection failed.");
            }
            finally
            {
                isLoading = false;
            }
        }

        private void Cancel()
        {
            DialogService.Close(false);
        }
    }
}