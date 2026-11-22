using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechXPress_Api.Models
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }
        public int UserID { get; set; }

        [ForeignKey(nameof(UserID))]
        public User User { get; set; }
        public bool IsAvailable { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
        public string JobTitle { get; set; } = string.Empty;
    }
}
