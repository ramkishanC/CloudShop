using Microsoft.AspNetCore.Components;
using Web.UI.Client;
using Web.UI.Routes;

namespace Web.UI.Components.Layout
{
    public partial class CategorySidebar : ComponentBase
    {
        [Inject] ApiClient ApiClient { get; set; } = default!;

        [Inject]
        protected ApiClient Api { get; set; } = default!;

        protected List<string>? categories;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var response = await ApiClient.GetAsync<List<string>>(ApiRoutes.Products.GetCategories);
                categories = response ?? new List<string>();
            }
            catch (Exception)
            {
                categories = new List<string>(); 
            }
        }
    }
}