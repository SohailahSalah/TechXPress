using Microsoft.EntityFrameworkCore;
using TechXpress_Api.DTOs.Cart;
using TechXPress_Api.Data;
using TechXPress_Api.DTOs.Cart;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Models;

namespace TechXPress_Api.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItems>> GetUserCartAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserID == userId)
                .ToListAsync();
        }

        public async Task<CartItems?> GetByIdAsync(int cartItemId)
        {
            return await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CartItemID == cartItemId);
        }

        public async Task<CartItems?> GetByUserAndProductAsync(int userId, int productId)
        {
            return await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.UserID == userId && c.ProductID == productId);
        }

        public async Task<CartItems> AddAsync(CartItems cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();
            return cartItem;
        }

   

        public async Task<CartItems?> DeleteAsync(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
                return null;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return cartItem;
        }

        public async Task ClearUserCartAsync(int userId)
        {
            var items = await _context.CartItems
                .Where(c => c.UserID == userId)
                .ToListAsync();

            if (items.Count > 0)
            {
                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<CartItems?> UpdateQuantityAsync(int cartItemId, UpdateCartItemDTO updateDto)
        {
            var existingItem = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CartItemID == cartItemId);

            if (existingItem == null)
                return null;

            existingItem.Quantity = updateDto.Quantity;
            await _context.SaveChangesAsync();
            return existingItem;
        }
    }
}