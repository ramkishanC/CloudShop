using Microsoft.AspNetCore.Components;
using Web.UI.Client;
using Web.UI.Routes;

namespace Web.UI.Components.Layout
{
    public partial class CategorySidebar : ComponentBase
    {
        [Inject]
        protected ApiClient Api { get; set; } = default!;

        protected List<string>? categories;

        protected override async Task OnInitializedAsync()
        {
            categories = await Api.GetAsync<List<string>>(ApiRoutes.Products.GetCategories);

            if (categories == null)
            {
                categories = new List<string>();
            }
        }
    }
}