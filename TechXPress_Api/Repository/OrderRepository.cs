using Microsoft.EntityFrameworkCore;
using TechXpress_Api.DTOs.Order;
using TechXPress_Api.Data;
using TechXPress_Api.DTOs.Order;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Models;

namespace TechXPress_Api.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .ToListAsync();
        }

        public async Task<List<Order>> GetByUserIdAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Where(o => o.UserID == userId)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);
        }

        public async Task<Order> CreateFromCartAsync(int userId)
        {
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserID == userId)
                .ToListAsync();

            if (cartItems.Count == 0)
                throw new InvalidOperationException("Cart is empty");

            decimal totalPrice = 0;
            var orderDetailsList = new List<OrderDetails>();

            foreach (var item in cartItems)
            {
                decimal unitPrice = item.Product?.Price ?? 0;
                totalPrice += unitPrice * item.Quantity;

                orderDetailsList.Add(new OrderDetails
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice
                });
            }

            var order = new Order
            {
                UserID = userId,
                OrderDate = DateTime.UtcNow,
                TotalPrice = totalPrice,
                OrderStatus = OrderStatus.Pending,
                OrderDetails = orderDetailsList
            };

            await _context.Orders.AddAsync(order);
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(order.OrderID) ?? order;
        }

        public async Task<Order?> UpdateStatusAsync(int orderId, UpdateOrderStatusDTO statusDto)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order == null)
                return null;

            order.OrderStatus = statusDto.OrderStatus;
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> DeleteAsync(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                return null;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return order;
        }

        
    }
}