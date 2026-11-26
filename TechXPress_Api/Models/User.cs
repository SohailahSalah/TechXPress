using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TechXPress_Api.Models
{
    public class User : IdentityUser<int>
    {
        [Key]
        
        public string Name { get; set; } = string.Empty;
        
        
        public string? Address { get; set; }
        
        public Admin? Admin { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}