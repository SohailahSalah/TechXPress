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
        [HttpPost]
        public IActionResult Contact([FromBody] ContactMessageDTO model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.FullName) ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Message))
            {
                return BadRequest(new { message = "Please fill in all fields." });
            }

            return Ok(new { message = "Message sent successfully." });
        }
        public IActionResult Contact()
        {
            return View("~/Views/Contact.cshtml");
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
    public class ContactMessageDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
