using TechXpress_Api.DTOs.Cart;
using TechXPress_Api.DTOs.Cart;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class CartMappers
    {
        public static CartItemDTO ToCartItemDto(this CartItems cartItem)
        {
            return new CartItemDTO
            {
                CartItemID = cartItem.CartItemID,
                UserID = cartItem.UserID,
                ProductID = cartItem.ProductID,
                ProductName = cartItem.Product?.Name,
                ProductImage = cartItem.Product?.Image,
                UnitPrice = cartItem.Product?.Price ?? 0,
                Quantity = cartItem.Quantity
            };
        }

        public static CartItems ToCartItemFromAddDto(this AddToCartDTO addDto)
        {
            return new CartItems
            {
                UserID = addDto.UserID,
                ProductID = addDto.ProductID,
                Quantity = addDto.Quantity
            };
        }
    }
}