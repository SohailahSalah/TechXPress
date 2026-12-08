using System.ComponentModel.DataAnnotations;

using TechXPress_Api.Models;

namespace TechXpress_Api.DTOs.Order
{
    public class UpdateOrderStatusDTO
    {
        [EnumDataType(typeof(OrderStatus), ErrorMessage = "Invalid order status.")]
        public OrderStatus OrderStatus { get; set; }
    }
}