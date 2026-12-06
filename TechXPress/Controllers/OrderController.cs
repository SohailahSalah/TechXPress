using Microsoft.AspNetCore.Mvc;
using TechXPress.Models.Account;
using TechXPress.Models.Cart;
using TechXPress.Models.Order;

namespace TechXPress.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient _httpClient;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("TechXPressApi");
        }

        [HttpGet]
        public async Task<IActionResult> Track(int id)
        {
            var order = await _httpClient.GetFromJsonAsync<OrderDTO>($"api/orders/{id}");
            if (order == null)
                return NotFound();

            var user = await _httpClient.GetFromJsonAsync<UserDTO>($"api/account/users/{order.UserID}");
            ViewBag.User = user;

            return View("~/Views/Tracking.cshtml", order);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            int userId = HttpContext.Session.GetInt32("UserID") ?? 1;

            var cartItems = await _httpClient.GetFromJsonAsync<List<CartItemDTO>>($"api/cart/{userId}");
            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var user = await _httpClient.GetFromJsonAsync<UserDTO>($"api/account/users/{userId}");
            ViewBag.User = user;

            return View("~/Views/Checkout.cshtml", cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout([FromForm] string? fullName, [FromForm] string? phone, [FromForm] string? streetAddress, [FromForm] string? city, [FromForm] bool saveAddress)
        {
            int userId = HttpContext.Session.GetInt32("UserID") ?? 1;

            if (saveAddress)
            {
                var currentUser = await _httpClient.GetFromJsonAsync<UserDTO>($"api/account/users/{userId}");
                if (currentUser != null)
                {
                    currentUser.Name = string.IsNullOrWhiteSpace(fullName) ? currentUser.Name : fullName;
                    currentUser.PhoneNumber = string.IsNullOrWhiteSpace(phone) ? currentUser.PhoneNumber : phone;
                    currentUser.Address = string.IsNullOrWhiteSpace(streetAddress)
                        ? currentUser.Address
                        : $"{streetAddress}{(string.IsNullOrWhiteSpace(city) ? "" : ", " + city)}";

                    await _httpClient.PutAsJsonAsync($"api/account/users/{userId}", currentUser);
                }
            }

            var response = await _httpClient.PostAsync($"api/orders/checkout/{userId}", null);
            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Cart");
            }

            var createdOrder = await response.Content.ReadFromJsonAsync<OrderDTO>();
            if (createdOrder != null)
            {
                return RedirectToAction("Track", new { id = createdOrder.OrderID });
            }

            return RedirectToAction("Profile", "Account");
        }
    }
}
