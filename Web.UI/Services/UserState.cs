using System.Security.Claims;
using System.Text.Json;
using Web.UI.Enums;

namespace Web.UI.Services
{
    public static class UserState
    {
        public static bool IsLoggedIn { get; set; } = false;
        public static string CurrentUser { get; set; } = string.Empty;
        public static string Token { get; set; } = string.Empty;
        public static UserRole Role { get; set; } = UserRole.User; 
        public static Guid CurrentUserId { get; set; } = Guid.Empty;
        public static void SetState(string email, string token, string roleString)
        {
            IsLoggedIn = true;
            CurrentUser = email;
            Token = token;
            CurrentUserId = GetUserIdFromToken(token);

            if (Enum.TryParse<UserRole>(roleString, true, out var parsedRole))
            {
                Role = parsedRole;
            }
            else
            {
                Role = UserRole.User;
            }
        }

        private static Guid GetUserIdFromToken(string token)
        {
            try
            {
                var payload = token.Split('.')[1];

                payload = payload.Replace('-', '+').Replace('_', '/');
                payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

                var bytes = Convert.FromBase64String(payload);
                var json = System.Text.Encoding.UTF8.GetString(bytes);

                using (var doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty(ClaimTypes.NameIdentifier, out var subElement) && subElement.ValueKind == JsonValueKind.String)
                    {
                        if (Guid.TryParse(subElement.GetString(), out var userId))
                        {
                            return userId;
                        }
                    }
                    if (doc.RootElement.TryGetProperty("sub", out var subElementAlias) && subElementAlias.ValueKind == JsonValueKind.String)
                    {
                        if (Guid.TryParse(subElementAlias.GetString(), out var userId))
                        {
                            return userId;
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return Guid.Empty;
        }

        public static void Logout()
        {
            IsLoggedIn = false;
            CurrentUser = string.Empty;
            Token = string.Empty;
            Role = UserRole.User;
            CurrentUserId = Guid.Empty;
        }
    }
}
