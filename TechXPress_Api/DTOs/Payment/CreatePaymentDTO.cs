namespace TechXPress_Api.DTOs.Payment
{
    public class CreatePaymentDTO
    {
        public int OrderID { get; set; }
        public string? StripeChargeID { get; set; }
        public decimal Amount { get; set; }
    }
}
