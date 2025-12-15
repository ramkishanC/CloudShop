namespace Identity.API.ApiWrapper
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public string? Error { get; init; }
        public string? Message { get; set; }

        public ApiResponse(bool success, T? data = default, string? error = null)
        {
            Success = success;
            Data = data;
            Error = error;
        }
        public ApiResponse() { }
    }
}
