using Web.UI.ApiWrapper;
using Web.UI.Client;
using Web.UI.DTOs;
using Web.UI.Routes;

namespace Web.UI.Services
{
    public class AuthUiService : IAuthUiService
    {
        private readonly ApiClient _api;
        public AuthUiService(ApiClient api) => _api = api;

        public async Task<ApiResponse<UserResponseDto>> Login(LoginRequestDto model)
        {
            var result = await _api.PostAsync<ApiResponse<UserResponseDto>>(ApiRoutes.Auth.Login, model);
            return result ?? new ApiResponse<UserResponseDto>(false, null, "Server Connection Error");
        }

        public async Task<ApiResponse<UserResponseDto>> Register(RegisterRequestDto model)
        {
            var result = await _api.PostAsync<ApiResponse<UserResponseDto>>(ApiRoutes.Auth.Register, model);
            return result ?? new ApiResponse<UserResponseDto>(false, null, "Server Connection Error");
        }
    }
}
