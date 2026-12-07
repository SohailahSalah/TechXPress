using System.ComponentModel.DataAnnotations;

namespace TechXpress_Api.DTOs.Payment
{
    public class CreatePaymentDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Order ID must be greater than 0.")]
        public int OrderID { get; set; }

        [StringLength(200, ErrorMessage = "Stripe Charge ID cannot exceed 200 characters.")]
        public string? StripeChargeID { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }
    }
}