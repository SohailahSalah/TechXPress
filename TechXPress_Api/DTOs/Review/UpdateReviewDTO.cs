using System.ComponentModel.DataAnnotations;

namespace TechXpress_Api.DTOs.Review
{
    public class UpdateReviewDTO
    {
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public decimal Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
        public string? Comment { get; set; }
    }
}