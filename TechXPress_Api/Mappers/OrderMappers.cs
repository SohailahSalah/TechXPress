using TechXpress_Api.DTOs.Order;
using TechXPress_Api.DTOs.Order;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class OrderMappers
    {
        public static OrderDetailsDTO ToOrderDetailsDto(this OrderDetails details)
        {
            return new OrderDetailsDTO
            {
                OrderDetailsID = details.OrderDetailsID,
                ProductID = details.ProductID,
                ProductName = details.Product?.Name,
                ProductImage = details.Product?.Image,
                Quantity = details.Quantity,
                UnitPrice = details.UnitPrice
            };
        }

        public static OrderDTO ToOrderDto(this Order orderModel)
        {
            return new OrderDTO
            {
                OrderID = orderModel.OrderID,
                UserID = orderModel.UserID,
                UserName = orderModel.User?.Name,
                OrderDate = orderModel.OrderDate,
                TotalPrice = orderModel.TotalPrice,
                OrderStatus = orderModel.OrderStatus,
                OrderDetails = orderModel.OrderDetails.Select(d => d.ToOrderDetailsDto()).ToList()
            };
        }

        public static Order ToOrderFromCreateDto(this CreateOrderDTO orderDto)
        {
            return new Order
            {
                UserID = orderDto.UserID
            };
        }
    }
}