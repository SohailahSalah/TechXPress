using Microsoft.AspNetCore.Mvc;
using TechXPress.Models.Cart;

namespace TechXPress.Controllers
{
    public class CartController : Controller
    {
        private readonly HttpClient _httpClient;

        public CartController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("TechXPressApi");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int userId = HttpContext.Session.GetInt32("UserID") ?? 1;
            var cartItems = await _httpClient.GetFromJsonAsync<List<CartItemDTO>>($"api/cart/{userId}");

            return View("~/Views/Cart.cshtml", cartItems ?? new List<CartItemDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDTO dto)
        {
            dto.UserID = HttpContext.Session.GetInt32("UserID") ?? 1;
            if (dto.Quantity <= 0) dto.Quantity = 1;

            var response = await _httpClient.PostAsJsonAsync("api/cart", dto);
            if (!response.IsSuccessStatusCode)
                return BadRequest(new { message = "Failed to add product." });

            var cartItems = await _httpClient.GetFromJsonAsync<List<CartItemDTO>>($"api/cart/{dto.UserID}");
            int totalCount = cartItems?.Sum(i => i.Quantity) ?? 0;

            return Ok(new { count = totalCount });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateCartItemDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/cart/{id}", dto);
            if (!response.IsSuccessStatusCode)
                return BadRequest(new { message = "Failed to update quantity." });

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/cart/{id}");
            if (!response.IsSuccessStatusCode)
                return BadRequest(new { message = "Failed to remove item." });

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            int userId = HttpContext.Session.GetInt32("UserID") ?? 1;
            var response = await _httpClient.DeleteAsync($"api/cart/clear/{userId}");
            if (!response.IsSuccessStatusCode)
                return BadRequest(new { message = "Failed to clear cart." });

            return Ok();
        }


        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            int userId = HttpContext.Session.GetInt32("UserID") ?? 1;
            var cartItems = await _httpClient.GetFromJsonAsync<List<CartItemDTO>>($"api/cart/{userId}");
            int totalCount = cartItems?.Sum(i => i.Quantity) ?? 0;

            return Ok(new { count = totalCount });
        }
    }
}
