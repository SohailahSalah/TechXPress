namespace TechXPress_Api.DTOs.Account
{
    public class UserDTO
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsAdmin { get; set; }
        public string? Token { get; set; }
    }
}
