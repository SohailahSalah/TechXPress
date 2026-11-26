using Microsoft.EntityFrameworkCore;
using TechXPress_Api.Data;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Models;

namespace TechXPress_Api.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments.ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(int paymentId)
        {
            return await _context.Payments.FindAsync(paymentId);
        }

        public async Task<Payment?> GetByOrderIdAsync(int orderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderID == orderId);
        }

        public async Task<Payment> CreateAsync(Payment paymentModel)
        {
            paymentModel.PaymentStatus = PaymentStatus.Pending;
            paymentModel.PaymentDate = DateTime.UtcNow;

            await _context.Payments.AddAsync(paymentModel);
            await _context.SaveChangesAsync();
            return paymentModel;
        }

        public async Task<Payment?> UpdateStatusAsync(int paymentId, PaymentStatus status)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null)
                return null;

            payment.PaymentStatus = status;
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> DeleteAsync(int paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null)
                return null;

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return payment;
        }
    }
}