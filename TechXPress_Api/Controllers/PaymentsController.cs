using Microsoft.AspNetCore.Mvc;
using TechXpress_Api.DTOs.Payment;

using TechXPress_Api.Interfaces;
using TechXPress_Api.Mappers;
using TechXPress_Api.Models;

namespace TechXPress_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IOrderRepository _orderRepo;

        public PaymentsController(IPaymentRepository paymentRepo, IOrderRepository orderRepo)
        {
            _paymentRepo = paymentRepo;
            _orderRepo = orderRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var payments = await _paymentRepo.GetAllAsync();
            var dtos = payments.Select(p => p.ToPaymentDto()).ToList();
            return Ok(dtos);
        }

        [HttpGet("{paymentId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int paymentId)
        {
            var payment = await _paymentRepo.GetByIdAsync(paymentId);
            if (payment == null)
                return NotFound();

            return Ok(payment.ToPaymentDto());
        }

        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrderId([FromRoute] int orderId)
        {
            var payment = await _paymentRepo.GetByOrderIdAsync(orderId);
            if (payment == null)
                return NotFound();

            return Ok(payment.ToPaymentDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDTO paymentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = await _orderRepo.GetByIdAsync(paymentDto.OrderID);
            if (order == null)
                return NotFound("Order not found");

            var paymentModel = paymentDto.ToPaymentFromCreateDto();
            await _paymentRepo.CreateAsync(paymentModel);

            return CreatedAtAction(nameof(GetById), new { paymentId = paymentModel.PaymentID }, paymentModel.ToPaymentDto());
        }

        [HttpPut("{paymentId:int}/status")]
        public async Task<IActionResult> UpdateStatus([FromRoute] int paymentId, [FromBody] PaymentStatus status)
        {
            var updated = await _paymentRepo.UpdateStatusAsync(paymentId, status);
            if (updated == null)
                return NotFound();

            return Ok(updated.ToPaymentDto());
        }

        [HttpDelete("{paymentId:int}")]
        public async Task<IActionResult> Delete([FromRoute] int paymentId)
        {
            var deleted = await _paymentRepo.DeleteAsync(paymentId);
            if (deleted == null)
                return NotFound();

            return NoContent();
        }
    }
}