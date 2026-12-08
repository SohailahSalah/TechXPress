using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TechXPress.Models.Payment;
using TechXPress.Models.Product;
//using TechXPress.Models;

namespace TechXPress.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("TechXPressApi");
        }
        public async Task<IActionResult> Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("Orders", "AdminOrders");
            }
            var products = await _httpClient.GetFromJsonAsync<List<ProductDTO>>("api/products");
            return View(products ?? new List<ProductDTO>());
        }
        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _httpClient.GetFromJsonAsync<ProductDTO>($"api/products/{id}");
            if (product == null)
                return NotFound();

            return View("~/Views/ProductDetails.cshtml", product);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View("~/Views/Contact.cshtml");
        }
        [HttpGet]
        public async Task<IActionResult> Success(int? orderId)
        {
            var paymentModel = new PaymentDTO
            {
                OrderID = orderId ?? 0,
                Amount = 0
            };

            var userEmail = User.FindFirst(
                System.Security.Claims.ClaimTypes.Email)?.Value;

            ViewBag.UserEmail = userEmail;

            if (orderId.HasValue && orderId.Value > 0)
            {
                var token = HttpContext.Session.GetString("JwtToken");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            "Bearer", token);
                }

                var response = await _httpClient.GetAsync(
                    $"api/orders/{orderId.Value}");

                if (response.IsSuccessStatusCode)
                {
                    var order = await response.Content.ReadFromJsonAsync<
                        TechXPress.Models.Order.OrderDTO>();

                    if (order != null)
                    {
                        paymentModel.OrderID = order.OrderID;
                        paymentModel.Amount = order.TotalPrice;
                    }
                }
            }

            return View(paymentModel);
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
//using Microsoft.AspNetCore.Mvc;
//using System.Diagnostics;
//using TechXPress.Models.Payment;
//using TechXPress.Models.Product;
////using TechXPress.Models;

//namespace TechXPress.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly HttpClient _httpClient;

//        public HomeController(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("TechXPressApi");
//        }
//        public async Task<IActionResult> Index()
//        {
//            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Admin"))
//            {
//                return RedirectToAction("Orders", "AdminOrders");
//            }
//            var products = await _httpClient.GetFromJsonAsync<List<ProductDTO>>("api/products");
//            return View(products ?? new List<ProductDTO>());
//        }
//        public async Task<IActionResult> ProductDetails(int id)
//        {
//            var product = await _httpClient.GetFromJsonAsync<ProductDTO>($"api/products/{id}");
//            if (product == null)
//                return NotFound();

//            return View("~/Views/ProductDetails.cshtml", product);
//        }

//        public IActionResult Privacy()
//        {
//            return View();
//        }
//        [HttpGet]
//        public async Task<IActionResult> Success(int? orderId)
//        {
//            var paymentModel = new PaymentDTO
//            {
//                OrderID = orderId ?? 0,
//                Amount = 0
//            };

//            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
//            ViewBag.UserEmail = userEmail;

//            if (orderId.HasValue && orderId.Value > 0)
//            {
//                var token = HttpContext.Session.GetString("JwtToken");
//                if (!string.IsNullOrEmpty(token))
//                {
//                    _httpClient.DefaultRequestHeaders.Authorization =
//                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
//                }

//                var response = await _httpClient.GetAsync($"api/orders/{orderId.Value}");
//                if (response.IsSuccessStatusCode)
//                {
//                    var order = await response.Content.ReadFromJsonAsync<TechXPress.Models.Order.OrderDTO>();
//                    if (order != null)
//                    {
//                        paymentModel.OrderID = order.OrderID;
//                        paymentModel.Amount = order.TotalPrice;
//                    }
//                }
//            }

//            return View(paymentModel);
//        }


//        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        //public IActionResult Error()
//        //{
//        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        //}
//    }
//}
