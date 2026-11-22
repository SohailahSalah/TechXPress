namespace TechXPress_Api.DTOs.Review
{
    public class ReviewDTO
    {
        public int ReviewID { get; set; }
        public int UserID { get; set; }
        public string? UserName { get; set; }
        public int ProductID { get; set; }
        public decimal Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
