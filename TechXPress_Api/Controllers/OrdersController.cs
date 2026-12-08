using Microsoft.AspNetCore.Mvc;
using TechXpress_Api.DTOs.Order;

using TechXPress_Api.Interfaces;
using TechXPress_Api.Mappers;

namespace TechXPress_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;

        public OrdersController(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderRepo.GetAllAsync();
            var orderDtos = orders.Select(o => o.ToOrderDto()).ToList();
            return Ok(orderDtos);
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetByUserId([FromRoute] int userId)
        {
            var orders = await _orderRepo.GetByUserIdAsync(userId);
            var orderDtos = orders.Select(o => o.ToOrderDto()).ToList();
            return Ok(orderDtos);
        }

        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                return NotFound();

            return Ok(order.ToOrderDto());
        }

        [HttpPost("checkout/{userId:int}")]
        public async Task<IActionResult> CreateFromCart([FromRoute] int userId)
        {
            try
            {
                var order = await _orderRepo.CreateFromCartAsync(userId);
                return CreatedAtAction(nameof(GetById), new { orderId = order.OrderID }, order.ToOrderDto());
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{orderId:int}/status")]
        public async Task<IActionResult> UpdateStatus([FromRoute] int orderId, [FromBody] UpdateOrderStatusDTO statusDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _orderRepo.UpdateStatusAsync(orderId, statusDto);
            if (updated == null)
                return NotFound();

            return Ok(updated.ToOrderDto());
        }

        [HttpDelete("{orderId:int}")]
        public async Task<IActionResult> Delete([FromRoute] int orderId)
        {
            var deleted = await _orderRepo.DeleteAsync(orderId);
            if (deleted == null)
                return NotFound();

            return NoContent();
        }
    }
}