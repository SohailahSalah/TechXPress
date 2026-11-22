using TechXPress_Api.DTOs.Account;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class AccountMappers
    {
        public static UserDTO ToUserDto(this User userModel, string? token = null)
        {
            return new UserDTO
            {
                UserID = userModel.UserID,
                Name = userModel.Name,
                Email = userModel.Email,
                Address = userModel.Address,
                PhoneNumber = userModel.PhoneNumber,
                IsAdmin = userModel.Admin != null,
                Token = token
            };
        }

        public static User ToUserFromRegisterDto(this RegisterDTO registerDto, string passwordHash)
        {
            return new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                Address = registerDto.Address,
                PhoneNumber = registerDto.PhoneNumber
            };
        }

        public static AdminDTO ToAdminDto(this Admin adminModel)
        {
            return new AdminDTO
            {
                AdminID = adminModel.AdminID,
                UserID = adminModel.UserID,
                Name = adminModel.User?.Name ?? string.Empty,
                Email = adminModel.User?.Email ?? string.Empty,
                IsAvailable = adminModel.IsAvailable,
                Salary = adminModel.Salary,
                JobTitle = adminModel.JobTitle
            };
        }

        public static Admin ToAdminFromCreateDto(this CreateAdminDTO adminDto)
        {
            return new Admin
            {
                UserID = adminDto.UserID,
                IsAvailable = adminDto.IsAvailable,
                Salary = adminDto.Salary,
                JobTitle = adminDto.JobTitle
            };
        }
    }
}