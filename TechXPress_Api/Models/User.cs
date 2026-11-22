using System.ComponentModel.DataAnnotations;

namespace TechXPress_Api.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public Admin? Admin { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}