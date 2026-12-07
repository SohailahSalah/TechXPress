using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechXpress_Api.DTOs.Product;
using TechXPress_Api.DTOs.Product;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Mappers;

namespace TechXPress_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductsController(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productRepo.GetAllAsync();
            var productDtos = products.Select(p => p.ToProductDto()).ToList();
            return Ok(productDtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product.ToProductDto());
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDTO productDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _categoryRepo.CategoryExistsAsync(productDto.CategoryID))
                return BadRequest("Category does not exist");

            var productModel = productDto.ToProductFromCreateDto();
            await _productRepo.CreateAsync(productModel);

            var createdProduct = await _productRepo.GetByIdAsync(productModel.ProductID);
            return CreatedAtAction(nameof(GetById), new { id = productModel.ProductID }, (createdProduct ?? productModel).ToProductDto());
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateProductDTO updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _categoryRepo.CategoryExistsAsync(updateDto.CategoryID))
                return BadRequest("Category does not exist");

            var productModel = await _productRepo.UpdateAsync(id, updateDto);
            if (productModel == null)
                return NotFound();

            var updatedProduct = await _productRepo.GetByIdAsync(productModel.ProductID);
            return Ok((updatedProduct ?? productModel).ToProductDto());
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var productModel = await _productRepo.DeleteAsync(id);
            if (productModel == null)
                return NotFound();

            return NoContent();
        }
    }
}