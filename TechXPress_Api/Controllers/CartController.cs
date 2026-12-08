using Microsoft.AspNetCore.Mvc;
using TechXPress_Api.DTOs.Cart;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Mappers;
using TechXpress_Api.DTOs.Cart;

namespace TechXPress_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartController(ICartRepository cartRepo, IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetUserCart([FromRoute] int userId)
        {
            var items = await _cartRepo.GetUserCartAsync(userId);
            var dtos = items.Select(i => i.ToCartItemDto()).ToList();
            return Ok(dtos);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDTO addDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productRepo.GetByIdAsync(addDto.ProductID);
            if (product == null)
                return NotFound("Product not found");

            var existingItem = await _cartRepo.GetByUserAndProductAsync(addDto.UserID, addDto.ProductID);
            if (existingItem != null)
            {
                var updated = await _cartRepo.UpdateQuantityAsync(existingItem.CartItemID, new UpdateCartItemDTO
                {
                    Quantity = existingItem.Quantity + addDto.Quantity
                });
                return Ok(updated?.ToCartItemDto());
            }

            var cartItem = addDto.ToCartItemFromAddDto();
            await _cartRepo.AddAsync(cartItem);
            var created = await _cartRepo.GetByIdAsync(cartItem.CartItemID);

            return Ok((created ?? cartItem).ToCartItemDto());
        }

        [HttpPut("{cartItemId:int}")]
        public async Task<IActionResult> UpdateQuantity([FromRoute] int cartItemId, [FromBody] UpdateCartItemDTO updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _cartRepo.UpdateQuantityAsync(cartItemId, updateDto);
            if (updated == null)
                return NotFound();

            return Ok(updated.ToCartItemDto());
        }

        [HttpDelete("{cartItemId:int}")]
        public async Task<IActionResult> DeleteItem([FromRoute] int cartItemId)
        {
            var deleted = await _cartRepo.DeleteAsync(cartItemId);
            if (deleted == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("clear/{userId:int}")]
        public async Task<IActionResult> ClearCart([FromRoute] int userId)
        {
            await _cartRepo.ClearUserCartAsync(userId);
            return NoContent();
        }
    }
}