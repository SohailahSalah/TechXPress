using System.ComponentModel.DataAnnotations;

namespace TechXPress_Api.DTOs.Account
{
    public class UserDTO
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string? Address { get; set; }

        [RegularExpression(@"^01\d{9}$", ErrorMessage = "Phone number must be a valid 11-digit Egyptian number.")]
        public string? PhoneNumber { get; set; }

        public bool IsAdmin { get; set; }

        public string? Token { get; set; }
    }
}