using Microsoft.AspNetCore.Mvc;
using TechXPress.Models;
using TechXPress.Models.Order;

public class AdminOrdersController : Controller
{
    private readonly HttpClient _httpClient;

    public AdminOrdersController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("TechXPressApi");
    }

    public async Task<IActionResult> Orders()
    {
        var orders = await _httpClient.GetFromJsonAsync<List<OrderDTO>>("api/orders");
        return View("~/Views/Admin/Orders.cshtml", orders ?? new List<OrderDTO>());
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var payload = new { OrderStatus = status };
        var response = await _httpClient.PutAsJsonAsync($"api/orders/{id}/status", payload);

        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Failed to update order status.");
        }

        return Ok();
    }
}
