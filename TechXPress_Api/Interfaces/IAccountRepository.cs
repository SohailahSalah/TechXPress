using TechXPress_Api.DTOs.Account;
using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface IAccountRepository
    {
        Task<(bool Success, string? Error, User? User, string? Token)> RegisterUserAsync(RegisterDTO registerDto);
        Task<(bool Success, string? Error, User? User, string? Token)> LoginUserAsync(LoginDTO loginDto);
        Task<(bool Success, string? Error, User? User, string? Token)> GoogleLoginAsync(string email, string? fullName);
        Task<User?> UpdateUserAsync(int userId, UserDTO userDto);
        Task<User?> GetUserByIdAsync(int userId);
        Task<List<User>> GetAllUsersAsync();
        Task<Admin?> CreateAdminAsync(CreateAdminDTO createAdminDto);
        Task<Admin?> GetAdminByIdAsync(int adminId);
        Task<List<Admin>> GetAllAdminsAsync();
    }
}