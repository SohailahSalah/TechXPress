using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetAllAsync();
        Task<Payment?> GetByIdAsync(int paymentId);
        Task<Payment?> GetByOrderIdAsync(int orderId);
        Task<Payment> CreateAsync(Payment paymentModel);
        Task<Payment?> UpdateStatusAsync(int paymentId, PaymentStatus status);
        Task<Payment?> DeleteAsync(int paymentId);
    }
}