using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TechXPress_Api.Data;
using TechXPress_Api.DTOs.Account;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Models;
using Microsoft.AspNetCore.Identity;

namespace TechXPress_Api.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly ITokenService _tokenService;

        public AccountRepository(
            ApplicationDbContext context,
            UserManager<User> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            ITokenService tokenService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
        }

        public async Task<(bool Success, string? Error, User? User, string? Token)> RegisterUserAsync(RegisterDTO registerDto)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
                return (false, "Email already exists", null, null);

            var user = new User
            {
                Name = registerDto.Name,
                UserName = registerDto.Email,
                Email = registerDto.Email,
                Address = registerDto.Address,
                PhoneNumber = registerDto.PhoneNumber
            };

            var createResult = await _userManager.CreateAsync(user, registerDto.Password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return (false, errors, null, null);
            }

            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole<int>("User"));

            await _userManager.AddToRoleAsync(user, "User");
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);

            return (true, null, user, token);
        }

        public async Task<(bool Success, string? Error, User? User, string? Token)> LoginUserAsync(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                return (false, "Invalid email or password", null, null);

            var passwordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!passwordValid)
                return (false, "Invalid email or password", null, null);

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);

            return (true, null, user, token);
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userManager.FindByIdAsync(userId.ToString());
        }
        public async Task<User?> UpdateUserAsync(int userId, UserDTO userDto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return null;

            user.Name = userDto.Name;
            user.Email = userDto.Email;
            user.UserName = userDto.Email;
            user.PhoneNumber = userDto.PhoneNumber;
            user.Address = userDto.Address;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return null;

            return user;
        }


        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _userManager.Users.ToListAsync();
        }

        public async Task<Admin?> CreateAdminAsync(CreateAdminDTO createAdminDto)
        {
            var user = await _userManager.FindByIdAsync(createAdminDto.UserID.ToString());
            if (user == null)
                return null;

            var alreadyAdmin = await _context.Admins.AnyAsync(a => a.UserID == createAdminDto.UserID);
            if (alreadyAdmin)
                return null;

            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole<int>("Admin"));

            if (!await _userManager.IsInRoleAsync(user, "Admin"))
                await _userManager.AddToRoleAsync(user, "Admin");

            var admin = new Admin
            {
                UserID = createAdminDto.UserID,
                IsAvailable = createAdminDto.IsAvailable,
                Salary = createAdminDto.Salary,
                JobTitle = createAdminDto.JobTitle
            };

            await _context.Admins.AddAsync(admin);
            await _context.SaveChangesAsync();
            return await GetAdminByIdAsync(admin.AdminID) ?? admin;
        }

        public async Task<Admin?> GetAdminByIdAsync(int adminId)
        {
            return await _context.Admins
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AdminID == adminId);
        }

        public async Task<List<Admin>> GetAllAdminsAsync()
        {
            return await _context.Admins
                .Include(a => a.User)
                .ToListAsync();
        }
        public async Task<(bool Success, string? Error, User? User, string? Token)> GoogleLoginAsync(string email, string? fullName)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                var displayName = string.IsNullOrWhiteSpace(fullName)
                    ? email.Split('@')[0]
                    : fullName.Trim();

                user = new User
                {
                    Name = displayName,
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var randomPassword = $"Google#{Guid.NewGuid():N}a1!";
                var createResult = await _userManager.CreateAsync(user, randomPassword);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return (false, errors, null, null);
                }

                if (!await _roleManager.RoleExistsAsync("User"))
                {
                    await _roleManager.CreateAsync(new IdentityRole<int>("User"));
                }

                await _userManager.AddToRoleAsync(user, "User");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);

            return (true, null, user, token);
        }
    }
}