using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using System.Security.Claims;
using TechXPress.Models.Account;
using TechXPress.Models.Cart;
using TechXPress.Models.Order;
using TechXPress.Models.Payment;

namespace TechXPress.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient _httpClient;

        public OrderController(IHttpClientFactory httpClientFactory)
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
        public async Task<IActionResult> Track(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
                return RedirectToAction("Login", "Account");

            AttachJwtToken();
            OrderDTO? order = null;

            if (id > 0)
            {
                var response = await _httpClient.GetAsync($"api/orders/{id}");
                if (response.IsSuccessStatusCode)
                {
                    order = await response.Content.ReadFromJsonAsync<OrderDTO>();
                }
            }
            else
            {
                var userOrdersRes = await _httpClient.GetAsync($"api/orders/user/{currentUserId.Value}");
                if (userOrdersRes.IsSuccessStatusCode)
                {
                    var orders = await userOrdersRes.Content.ReadFromJsonAsync<List<OrderDTO>>();
                    order = orders?.OrderByDescending(o => o.OrderID).FirstOrDefault();
                }
            }

            if (order == null)
                return RedirectToAction("Profile", "Account");

            var userRes = await _httpClient.GetAsync($"api/account/users/{order.UserID}");
            if (userRes.IsSuccessStatusCode)
            {
                ViewBag.User = await userRes.Content.ReadFromJsonAsync<UserDTO>();
            }

            return View("~/Views/Tracking.cshtml", order);
        }


        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }
            int userId = currentUserId.Value;
            AttachJwtToken();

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
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }
            int userId = currentUserId.Value;
            AttachJwtToken();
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
                return RedirectToAction("Payment", new { orderId = createdOrder.OrderID });
            }

            return RedirectToAction("Profile", "Account");
        }
        [HttpGet]
        public async Task<IActionResult> Payment(int? orderId)
        {
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            AttachJwtToken();

            OrderDTO? order = null;

            if (orderId.HasValue && orderId.Value > 0)
            {
                var response = await _httpClient.GetAsync($"api/orders/{orderId.Value}");
                if (response.IsSuccessStatusCode)
                {
                    order = await response.Content.ReadFromJsonAsync<OrderDTO>();
                }
            }
            else
            {
                var userOrdersResponse = await _httpClient.GetAsync($"api/orders/user/{currentUserId.Value}");
                if (userOrdersResponse.IsSuccessStatusCode)
                {
                    var orders = await userOrdersResponse.Content.ReadFromJsonAsync<List<OrderDTO>>();
                    order = orders?.OrderByDescending(o => o.OrderID).FirstOrDefault();
                }
            }

            ViewBag.Order = order;

            var paymentModel = new PaymentDTO
            {
                OrderID = order?.OrderID ?? (orderId ?? 0),
                Amount = order?.TotalPrice ?? 0
            };

            return View("~/Views/Payment.cshtml", paymentModel);
        }

    }
}
