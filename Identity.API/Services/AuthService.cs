using AutoMapper;
using Identity.API.ApiWrapper;
using Identity.API.DTOs;
using Identity.API.Entities;
using Identity.API.Enums;
using Identity.API.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config; // <--- Inject Configuration

        public AuthService(IUserRepository repo, IMapper mapper, IConfiguration config)
        {
            _repo = repo;
            _mapper = mapper;
            _config = config;
        }

        public async Task<ApiResponse<UserResponseDto>> LoginAsync(LoginRequestDto request)
        {
            // 1. Check Database
            var user = await _repo.GetByEmailAsync(request.Email);

            // 2. Validate Password 
            if (user == null || user.PasswordHash != request.Password)
                return new ApiResponse<UserResponseDto>(false, null, "Invalid Credentials");

            // 3. Map to DTO
            var dto = _mapper.Map<UserResponseDto>(user);

            // 4. GENERATE JWT TOKEN
            dto.Token = GenerateToken(user);

            return new ApiResponse<UserResponseDto>(true, dto);
        }

        public async Task<ApiResponse<UserResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            if (await _repo.ExistsAsync(request.Email))
                return new ApiResponse<UserResponseDto>(false, null, "Email already exists");

            var user = _mapper.Map<User>(request);
            user.Id = Guid.NewGuid();
            user.PasswordHash = request.Password;

            await _repo.AddAsync(user);

            var dto = _mapper.Map<UserResponseDto>(user);

            // Generate token immediately 
            dto.Token = GenerateToken(user);

            return new ApiResponse<UserResponseDto>(true, dto);
        }

        // Helper Method to generate Token
        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())            
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "CloudShop",
                audience: "CloudShop",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<IEnumerable<UserAdminDto>> GetAllUsersAsync() // <-- Change return type
        {
            var users = await _repo.GetAllUsersAsync();
            return _mapper.Map<IEnumerable<UserAdminDto>>(users);
        }

        public async Task UpdateUserRoleAsync(Guid id, string newRole)
        {
            var users = await _repo.GetAllUsersAsync();
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                if (Enum.TryParse<UserRole>(newRole, true, out var parsedRole))
                {
                    user.Role = parsedRole;
                    await _repo.UpdateUserAsync(user);
                }
                else
                {
                    Console.WriteLine($"Invalid Role provided: {newRole}");
                }
            }
        }


        public async Task<ApiResponse<UserProfileDto>> GetProfileAsync(Guid userId)
        {
            var user = await _repo.GetByIdAsync(userId);
            if (user == null) return new ApiResponse<UserProfileDto>(false, null, "User not found");

            var dto = _mapper.Map<UserProfileDto>(user);
            return new ApiResponse<UserProfileDto>(true, dto);
        }

        public async Task<ApiResponse<bool>> UpdateProfileAsync(Guid userId, UserProfileDto model)
        {
            var user = await _repo.GetByIdAsync(userId);
            if (user == null) return new ApiResponse<bool>(false, false, "User not found");

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.City = model.City;
            user.State = model.State;
            user.ZipCode = model.ZipCode;
            user.Country = model.Country;

            await _repo.UpdateUserAsync(user);

            return new ApiResponse<bool>(true, true, "Profile updated successfully");
        }

        public async Task<ApiResponse<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto model)
        {
            var user = await _repo.GetByIdAsync(userId);
            if (user == null)
                return new ApiResponse<bool>(false, false, "User not found.");

            if (user.PasswordHash != model.CurrentPassword)
            {
                return new ApiResponse<bool>(false, false, "Incorrect current password.");
            }

            user.PasswordHash = model.NewPassword;
            await _repo.UpdateUserAsync(user);

            return new ApiResponse<bool>(true, true, "Password changed successfully.");
        }

        //needs to implmement ForgotPasswordAsync and ResetPasswordAsync methods
        public async Task<ApiResponse<bool>> ForgotPasswordAsync(string email)
        {
            var user = await _repo.GetByEmailAsync(email);

            // dont nereveal if user exists
            if (user == null)
                return new ApiResponse<bool>(true, true, "OTP sent if account exists.");

            //  HARDCODED OTP 
            string otp = "123456";

            // For now
            Console.WriteLine($"[AUTH SERVICE] Generated OTP for {email}: {otp}");

            return new ApiResponse<bool>(true, true, "OTP sent successfully.");
        }

        public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto model)
        {
            var user = await _repo.GetByEmailAsync(model.Email);
            if (user == null) return new ApiResponse<bool>(false, false, "Invalid request.");

            if (model.Otp != "123456")
            {
                return new ApiResponse<bool>(false, false, "Invalid or expired OTP.");
            }

            user.PasswordHash = model.NewPassword;
            await _repo.UpdateUserAsync(user);

            return new ApiResponse<bool>(true, true, "Password reset successfully.");
        }
    }
}
