using System.ComponentModel.DataAnnotations;

using TechXPress_Api.Models;

namespace TechXpress_Api.DTOs.Payment
{
    public class UpdatePaymentStatusDTO
    {
        [EnumDataType(typeof(PaymentStatus), ErrorMessage = "Invalid payment status.")]
        public PaymentStatus PaymentStatus { get; set; }
    }
}