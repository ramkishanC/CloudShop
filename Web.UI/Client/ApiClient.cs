namespace Web.UI.Client
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        public ApiClient(HttpClient http) => _http = http;

        public async Task<T?> PostAsync<T>(string url, object payload)
        {
            var res = await _http.PostAsJsonAsync(url, payload);
            // Even if 400 Bad Request, we might want to read the body for error messages
            if (!res.IsSuccessStatusCode)
            {
                // Try to deserialize error response if possible, else return default
                try { return await res.Content.ReadFromJsonAsync<T>(); }
                catch { return default; }
            }
            return await res.Content.ReadFromJsonAsync<T>();
        }
    }
}
