using System.ComponentModel.DataAnnotations;

namespace TechXpress_Api.DTOs.Cart
{
    public class UpdateCartItemDTO
    {
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; }
    }
}