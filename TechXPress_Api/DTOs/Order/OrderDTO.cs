using TechXPress_Api.Models;

namespace TechXPress_Api.DTOs.Order
{
    public class OrderDTO
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public string? UserName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public List<OrderDetailsDTO> OrderDetails { get; set; } = new List<OrderDetailsDTO>();
    }
}
