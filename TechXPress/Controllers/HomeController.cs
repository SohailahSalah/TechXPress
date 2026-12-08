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
        public IActionResult Success(PaymentDTO? model = null)
        {
            return View(model);
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
