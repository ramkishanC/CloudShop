using Web.UI.ApiWrapper;
using Web.UI.DTOs;

namespace Web.UI.Services
{
    public interface IAuthUiService
    {
        Task<ApiResponse<UserResponseDto>> Login(LoginRequestDto model);
        Task<ApiResponse<UserResponseDto>> Register(RegisterRequestDto model);
    }
}