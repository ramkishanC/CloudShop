namespace Web.UI.Client
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        public ApiClient(HttpClient http) => _http = http;


        public async Task<T?> GetAsync<T>(string url)
        {
            try
            {
                var res = await _http.GetAsync(url);
                if (!res.IsSuccessStatusCode) return default;
                return await res.Content.ReadFromJsonAsync<T>();
            }
            catch
            {
                return default;
            }
        }
        public async Task<T?> PostAsync<T>(string url, object payload)
        {
            var res = await _http.PostAsJsonAsync(url, payload);
            if (!res.IsSuccessStatusCode)
            {
                try { return await res.Content.ReadFromJsonAsync<T>(); }
                catch { return default; }
            }
            return await res.Content.ReadFromJsonAsync<T>();
        }
    }
}
