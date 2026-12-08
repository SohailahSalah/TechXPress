using System.ComponentModel.DataAnnotations;

namespace TechXpress_Api.DTOs.Order
{
    public class CreateOrderDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "User ID must be greater than 0.")]
        public int UserID { get; set; }
    }
}