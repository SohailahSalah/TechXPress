using Microsoft.AspNetCore.Mvc;
using TechXpress_Api.DTOs.Review;
using TechXPress_Api.DTOs.Review;
using TechXPress_Api.Interfaces;
using TechXPress_Api.Mappers;

namespace TechXPress_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewRepository _reviewRepo;
        private readonly IProductRepository _productRepo;

        public ReviewsController(IReviewRepository reviewRepo, IProductRepository productRepo)
        {
            _reviewRepo = reviewRepo;
            _productRepo = productRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewRepo.GetAllAsync();
            var dtos = reviews.Select(r => r.ToReviewDto()).ToList();
            return Ok(dtos);
        }

        [HttpGet("product/{productId:int}")]
        public async Task<IActionResult> GetByProductId([FromRoute] int productId)
        {
            var reviews = await _reviewRepo.GetByProductIdAsync(productId);
            var dtos = reviews.Select(r => r.ToReviewDto()).ToList();
            return Ok(dtos);
        }

        [HttpGet("{reviewId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int reviewId)
        {
            var review = await _reviewRepo.GetByIdAsync(reviewId);
            if (review == null)
                return NotFound();

            return Ok(review.ToReviewDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReviewDTO reviewDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productRepo.GetByIdAsync(reviewDto.ProductID);
            if (product == null)
                return NotFound("Product not found");

            var reviewModel = reviewDto.ToReviewFromCreateDto();
            await _reviewRepo.CreateAsync(reviewModel);

            return CreatedAtAction(nameof(GetById), new { reviewId = reviewModel.ReviewID }, reviewModel.ToReviewDto());
        }

        [HttpPut("{reviewId:int}")]
        public async Task<IActionResult> Update([FromRoute] int reviewId, [FromBody] UpdateReviewDTO updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _reviewRepo.UpdateAsync(reviewId, updateDto);
            if (updated == null)
                return NotFound();

            return Ok(updated.ToReviewDto());
        }

        [HttpDelete("{reviewId:int}")]
        public async Task<IActionResult> Delete([FromRoute] int reviewId)
        {
            var deleted = await _reviewRepo.DeleteAsync(reviewId);
            if (deleted == null)
                return NotFound();

            return NoContent();
        }
    }
}