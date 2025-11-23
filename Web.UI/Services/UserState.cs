namespace Web.UI.Services
{
    public static class UserState
    {
        public static bool IsLoggedIn { get; set; } = false;
        public static string CurrentUser { get; set; } = string.Empty;
        public static string Token { get; set; } = string.Empty;
        public static string Role { get; set; } = "User";
    }
}
