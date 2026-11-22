namespace TechXPress_Api.DTOs.Order
{
    public class OrderDetailsDTO
    {
        public int OrderDetailsID { get; set; }
        public int ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
