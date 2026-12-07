using TechXpress_Api.DTOs.Payment;
using TechXPress_Api.DTOs.Payment;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class PaymentMappers
    {
        public static PaymentDTO ToPaymentDto(this Payment paymentModel)
        {
            return new PaymentDTO
            {
                PaymentID = paymentModel.PaymentID,
                OrderID = paymentModel.OrderID,
                StripeChargeID = paymentModel.StripeChargeID,
                Amount = paymentModel.Amount,
                PaymentStatus = paymentModel.PaymentStatus,
                PaymentDate = paymentModel.PaymentDate
            };
        }

        public static Payment ToPaymentFromCreateDto(this CreatePaymentDTO paymentDto)
        {
            return new Payment
            {
                OrderID = paymentDto.OrderID,
                StripeChargeID = paymentDto.StripeChargeID,
                Amount = paymentDto.Amount
            };
        }
    }
}