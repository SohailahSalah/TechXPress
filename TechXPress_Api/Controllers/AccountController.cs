using Microsoft.AspNetCore.Mvc;
using TechXPress_Api.DTOs.Account;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Mappers;

namespace TechXPress_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _accountRepo;

        public AccountController(IAccountRepository accountRepo)
        {
            _accountRepo = accountRepo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _accountRepo.RegisterUserAsync(registerDto);
            if (!result.Success || result.User == null)
                return BadRequest(result.Error ?? "Registration failed");

            var userDto = result.User.ToUserDto();
            return CreatedAtAction(nameof(GetUserById), new { userId = result.User.Id }, new { User = userDto, Token = result.Token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _accountRepo.LoginUserAsync(loginDto);
            if (!result.Success || result.User == null)
                return Unauthorized(result.Error ?? "Invalid email or password");

            var userDto = result.User.ToUserDto();
            return Ok(new { User = userDto, Token = result.Token });
        }
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDTO googleDto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(googleDto.Email))
                return BadRequest("Email is required");

            var result = await _accountRepo.GoogleLoginAsync(googleDto.Email, googleDto.FullName);
            if (!result.Success || result.User == null)
                return BadRequest(result.Error ?? "Google login failed");

            var userDto = result.User.ToUserDto();
            return Ok(new { User = userDto, Token = result.Token });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _accountRepo.GetAllUsersAsync();
            var dtos = users.Select(u => u.ToUserDto()).ToList();
            return Ok(dtos);
        }

        [HttpGet("users/{userId:int}")]
        public async Task<IActionResult> GetUserById([FromRoute] int userId)
        {
            var user = await _accountRepo.GetUserByIdAsync(userId);
            if (user == null)
                return NotFound();

            return Ok(user.ToUserDto());
        }
        [HttpPut("users/{userId:int}")]
        public async Task<IActionResult> UpdateUser([FromRoute] int userId, [FromBody] UserDTO userDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedUser = await _accountRepo.UpdateUserAsync(userId, userDto);
            if (updatedUser == null)
                return NotFound();

            return Ok(updatedUser.ToUserDto());
        }


        [HttpPost("admins")]
        public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminDTO createAdminDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var admin = await _accountRepo.CreateAdminAsync(createAdminDto);
            if (admin == null)
                return BadRequest("User not found or already an admin");

            return CreatedAtAction(nameof(GetAdminById), new { adminId = admin.AdminID }, admin.ToAdminDto());
        }

        [HttpGet("admins")]
        public async Task<IActionResult> GetAllAdmins()
        {
            var admins = await _accountRepo.GetAllAdminsAsync();
            var dtos = admins.Select(a => a.ToAdminDto()).ToList();
            return Ok(dtos);
        }

        [HttpGet("admins/{adminId:int}")]
        public async Task<IActionResult> GetAdminById([FromRoute] int adminId)
        {
            var admin = await _accountRepo.GetAdminByIdAsync(adminId);
            if (admin == null)
                return NotFound();

            return Ok(admin.ToAdminDto());
        }
    }
    public class GoogleLoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
    }
}