namespace TechXPress_Api.DTOs.Account
{
    public class AdminDTO
    {
        public int AdminID { get; set; }
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public decimal Salary { get; set; }
        public string JobTitle { get; set; } = string.Empty;
    }
}
