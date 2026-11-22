namespace TechXPress_Api.DTOs.Account
{
    public class CreateAdminDTO
    {
        public int UserID { get; set; }
        public bool IsAvailable { get; set; } = true;
        public decimal Salary { get; set; }
        public string JobTitle { get; set; } = string.Empty;
    }
}
