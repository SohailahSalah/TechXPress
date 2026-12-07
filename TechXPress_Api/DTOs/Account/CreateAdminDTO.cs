using System.ComponentModel.DataAnnotations;

namespace TechXPress_Api.DTOs.Account
{
    public class CreateAdminDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "UserID must be a valid positive number.")]
        public int UserID { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Range(0, double.MaxValue, ErrorMessage = "Salary cannot be negative.")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Job title is required.")]
        [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters.")]
        public string JobTitle { get; set; } = string.Empty;
    }
}