using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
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

        private async Task OnSubmit(Product product)
        {
            if (string.IsNullOrEmpty(product.ImageBase64))
            {
                Notify.Notify(NotificationSeverity.Warning, "Validation", "Please select a product image.");
                return;
            }

            isLoading = true;
            try
            {
                var response = await Http.PostAsJsonAsync(ApiRoutes.Admin.CreateProduct, newProduct);

                if (response.IsSuccessStatusCode)
                {
                    DialogService.Close(true);
                    Notify.Notify(NotificationSeverity.Success, "Success", "Product Created!");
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

        private async Task LoadFiles(InputFileChangeEventArgs e)
        {
            try
            {
                var file = e.File;

                long maxFileSize = 1024 * 1024 * 5;

                var buffer = new byte[file.Size];
                await file.OpenReadStream(maxFileSize).ReadAsync(buffer);

                string base64String = Convert.ToBase64String(buffer);

                newProduct.ImageBase64 = $"data:{file.ContentType};base64,{base64String}";

                StateHasChanged();
            }
            catch (Exception ex)
            {
                Notify.Notify(NotificationSeverity.Error, "Upload Failed", $"File is too large or invalid. (Max 5MB)");
                Console.WriteLine(ex.Message);
            }
        }
    }
}