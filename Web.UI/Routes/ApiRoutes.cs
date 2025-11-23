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
        }
        public static class Orders
        {
            public const string BaseRoute = Base + "/order";
            public static string GetByUserName(string userName) => $"{BaseRoute}/{userName}";
        }
        public static class Admin
        {
            public const string Stats =  Base + "/admin/stats";
            public const string BulkUpdate = Base + "/products/bulk";
            public const string UpdateProduct = Base + "/products";
        }
    }
}
