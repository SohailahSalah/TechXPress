using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechXPress.Models.Product;

[Authorize(Roles = "Admin")]
public class AdminProductsController : Controller
{
    private readonly HttpClient _httpClient;

    public AdminProductsController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("TechXPressApi");
    }

    public async Task<IActionResult> Products()
    {
        AttachJwtToken();
        var products = await _httpClient.GetFromJsonAsync<List<ProductDTO>>("api/products");
        return View("~/Views/Admin/Products.cshtml", products ?? new List<ProductDTO>());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDTO dto, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Make sure all data is entered correctly.";
            return RedirectToAction(nameof(Products));
        }

        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/images/products");
            Directory.CreateDirectory(folderPath);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            dto.Image = $"/assets/images/products/{fileName}";
        }
        AttachJwtToken();
        var response = await _httpClient.PostAsJsonAsync("api/products", dto);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Product saving failed";
        }

        return RedirectToAction(nameof(Products));
    }


    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateProductDTO dto, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "The modification data is incorrect.";
            return RedirectToAction(nameof(Products));
        }

        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/images/products");
            Directory.CreateDirectory(folderPath);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            dto.Image = $"/assets/images/products/{fileName}";
        }
        AttachJwtToken();
        var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Product modification failed.";
        }

        return RedirectToAction(nameof(Products));
    }


    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        AttachJwtToken();
        await _httpClient.DeleteAsync($"api/products/{id}");
        return RedirectToAction(nameof(Products));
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
}
