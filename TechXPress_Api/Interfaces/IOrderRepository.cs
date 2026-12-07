using TechXpress_Api.DTOs.Order;
using TechXPress_Api.DTOs.Order;
using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync();
        Task<List<Order>> GetByUserIdAsync(int userId);
        Task<Order?> GetByIdAsync(int orderId);
        Task<Order> CreateFromCartAsync(int userId);
        Task<Order?> UpdateStatusAsync(int orderId, UpdateOrderStatusDTO statusDto);
        Task<Order?> DeleteAsync(int orderId);
    }
}