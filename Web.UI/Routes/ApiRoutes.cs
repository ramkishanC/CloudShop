namespace Web.UI.Routes
{
    public static class ApiRoutes
    {
        // Pointing to GATEWAY (Port 5000)
        public const string Base = "http://localhost:5000/api";

        public static class Auth
        {
            public const string Login = Base + "/auth/login";
            public const string Register = Base + "/auth/register";
            public const string BaseRoute = Base + "/auth";
        }
        public static class Users
        {
            public const string GetAll = Base + "/auth/users";
            public static string UpdateRole(Guid id) => $"{Base}/auth/users/{id}/role";
        }
        public static class Basket
        {
            public const string BaseRoute = Base + "/basket";
            public const string Checkout = BaseRoute + "/checkout";
            public static string GetByUserName(string userName) => $"{BaseRoute}/{userName}";
        }
        public static class Products
        {
            public const string GetAll = Base + "/products";
            public const string GetCategories = Base + "/products/categories";
            public static string GetByCategory(string category) => $"{Base}/products?category={category}";
            public static string GetById(Guid id) => $"{Base}/products/{id}";
        }
        public static class Orders
        {
            public const string BaseRoute = Base + "/order";
            public static string GetByUserName(string userName) => $"{BaseRoute}/{userName}";
        }
        public static class Admin
        {
            public const string Stats = Base + "/admin/stats";

            public const string BulkUpdate = Base + "/products/bulk";

            public const string UpdateProduct = Base + "/products";

            public const string CreateProduct = Base + "/products";

            public const string GetAllOrders = Base + "/admin/orders";
            public static string UpdateOrderStatus(Guid id) => $"{Base}/admin/orders/{id}/status";
        }
        public static class Wishlist
        {
            public const string BaseRoute = Base + "/wishlist";
            public static string Get(string userName) => $"{BaseRoute}/{userName}";
            public static string Remove(string userName, Guid productId) => $"{BaseRoute}/{userName}/{productId}";
        }

        public static class Reviews
        {
            public const string BaseRoute = Base + "/reviews";
            public static string Get(Guid productId) => $"{BaseRoute}/{productId}";
            public static string GetSummary(Guid productId) => $"{BaseRoute}/summary/{productId}";
        }
    }
}
