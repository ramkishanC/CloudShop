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

        public async Task<ApiResponse<UserProfileDto>> GetProfile()
        {
            var url = $"{ApiRoutes.Auth.BaseRoute}/profile";
            return await _api.GetAsync<ApiResponse<UserProfileDto>>(url) ?? new ApiResponse<UserProfileDto>(false, null, "Failed to load profile");
        }

        public async Task<ApiResponse<bool>> UpdateProfile(UserProfileDto model)
        {
            var url = $"{ApiRoutes.Auth.BaseRoute}/profile";

            return await _api.PutAsync<ApiResponse<bool>>(url, model)
                   ?? new ApiResponse<bool>(false, false, "Failed to update");
        }

        public async Task<ApiResponse<bool>> ForgotPassword(string email)
        {
            var result = await _api.PostAsync<ApiResponse<bool>>(
                $"{ApiRoutes.Auth.BaseRoute}/forgot-password", new { Email = email });

            return result ?? new ApiResponse<bool>(false, false, "Connection failed");
        }

        public async Task<ApiResponse<bool>> ChangePassword(ChangePasswordRequestDto model)
        {
            var result = await _api.PostAsync<ApiResponse<bool>>(
                $"{ApiRoutes.Auth.BaseRoute}/change-password", model);

            return result ?? new ApiResponse<bool>(false, false, "Connection failed");
        }

        public async Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequestDto model)
        {
            var result = await _api.PostAsync<ApiResponse<bool>>(
                $"{ApiRoutes.Auth.BaseRoute}/reset-password", model);

            return result ?? new ApiResponse<bool>(false, false, "Connection failed");
        }
    }
}
