using TechXpress_Api.DTOs.Cart;

using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartItems>> GetUserCartAsync(int userId);
        Task<CartItems?> GetByIdAsync(int cartItemId);
        Task<CartItems?> GetByUserAndProductAsync(int userId, int productId);
        Task<CartItems> AddAsync(CartItems cartItem);
        Task<CartItems?> UpdateQuantityAsync(int cartItemId, UpdateCartItemDTO updateDto);
        Task<CartItems?> DeleteAsync(int cartItemId);
        Task ClearUserCartAsync(int userId);
        
    }
}