using System.Net.Http.Headers;

namespace Web.UI.Client
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        public ApiClient(HttpClient http) => _http = http;

        public void SetAuthToken(string token)
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _http.DefaultRequestHeaders.Authorization = null;
            }
        }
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

            if (res.Content.Headers.ContentLength == 0)
            {
                return default;
            }

            try
            {
                return await res.Content.ReadFromJsonAsync<T>();
            }
            catch (System.Text.Json.JsonException)
            {
                return default;
            }
        }

        public async Task<bool> DeleteAsync(string url)
        {
            var res = await _http.DeleteAsync(url);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> PostAsync(string url, object payload)
        {
            var res = await _http.PostAsJsonAsync(url, payload);
            return res.IsSuccessStatusCode;
        }


        public async Task<T?> PutAsync<T>(string url, object payload)
        {
            var response = await _http.PutAsJsonAsync(url, payload);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<T>();
            }
            return default;
        }
    }
}
