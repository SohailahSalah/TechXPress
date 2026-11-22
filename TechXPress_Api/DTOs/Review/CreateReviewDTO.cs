namespace TechXPress_Api.DTOs.Review
{
    public class CreateReviewDTO
    {
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public decimal Rating { get; set; }
        public string? Comment { get; set; }
    }
}
