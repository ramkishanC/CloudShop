using Identity.API.ApiWrapper;
using Identity.API.DTOs;

namespace Identity.API.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<UserResponseDto>> LoginAsync(LoginRequestDto request);
        Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterRequestDto request);
        Task<IEnumerable<UserAdminDto>> GetAllUsersAsync();
        Task UpdateUserRoleAsync(Guid id, string newRole);
        Task<ApiResponse<UserProfileDto>> GetProfileAsync(Guid userId);
        Task<ApiResponse<bool>> UpdateProfileAsync(Guid userId, UserProfileDto model);
        Task<ApiResponse<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto model);

        Task<ApiResponse<bool>> ForgotPasswordAsync(string email);
        Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto model);

    }
}
