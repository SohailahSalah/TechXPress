using Microsoft.AspNetCore.Mvc;
using TechXPress.Models.Cart;
using System.Security.Claims;

namespace TechXPress.Controllers
{
    public class CartController : Controller
    {
        private readonly HttpClient _httpClient;

        public CartController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("TechXPressApi");
        }
        private void AttachJwtToken()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int claimUserId))
            {
                return claimUserId;
            }

            var sessionUserId = HttpContext.Session.GetInt32("UserID");
            return sessionUserId.HasValue && sessionUserId.Value > 0 ? sessionUserId.Value : null;

        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }
            int userId = currentUserId.Value;
            AttachJwtToken();
            var cartItems = await _httpClient.GetFromJsonAsync<List<CartItemDTO>>($"api/cart/{userId}");

            return View("~/Views/Cart.cshtml", cartItems ?? new List<CartItemDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDTO dto)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Unauthorized(new { message = "Please log in first." });
            }
            AttachJwtToken();

            dto.UserID = currentUserId.Value;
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
            AttachJwtToken();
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
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Unauthorized(new { message = "Please log in first." });
            }
            int userId = currentUserId.Value;
            AttachJwtToken();
            var response = await _httpClient.DeleteAsync($"api/cart/clear/{userId}");
            if (!response.IsSuccessStatusCode)
                return BadRequest(new { message = "Failed to clear cart." });

            return Ok();
        }


        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Ok(new { count = 0 });
            }
            int userId = currentUserId.Value;
            AttachJwtToken();
            var cartItems = await _httpClient.GetFromJsonAsync<List<CartItemDTO>>($"api/cart/{userId}");
            int totalCount = cartItems?.Sum(i => i.Quantity) ?? 0;

            return Ok(new { count = totalCount });
        }
    }
}
