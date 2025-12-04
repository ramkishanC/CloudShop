using Microsoft.AspNetCore.Components;
using Radzen;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class ProductDetails
    {
        [Parameter] public Guid Id { get; set; }

        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;
        [Inject] protected NotificationService NotificationService { get; set; } = default!;

        private Product? product;
        private bool notFound = false;
        private int quantity = 1;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                product = await Http.GetFromJsonAsync<Product>(ApiRoutes.Products.GetById(Id));
            }
            catch
            {
                notFound = true;
            }
        }

        private async Task AddToCart()
        {
            if (!UserState.IsLoggedIn)
            {
                Nav.NavigateTo(PageRoutes.Login);
                return;
            }

            if (product == null) return;

            var userName = UserState.CurrentUser;
            ShoppingCart basket;

            try
            {
                var url = ApiRoutes.Basket.GetByUserName(userName);
                basket = await Http.GetFromJsonAsync<ShoppingCart>(url)
                         ?? new ShoppingCart { UserName = userName };
            }
            catch
            {
                basket = new ShoppingCart { UserName = userName };
            }

            var existing = basket.Items.FirstOrDefault(x => x.ProductId == product.Id.ToString());
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                basket.Items.Add(new ShoppingCartItem
                {
                    ProductId = product.Id.ToString(),
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            await Http.PostAsJsonAsync(ApiRoutes.Basket.BaseRoute, basket);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Added to Cart",
                Detail = $"{quantity} x {product.Name} added!",
                Duration = 2000
            });
        }
    }
}