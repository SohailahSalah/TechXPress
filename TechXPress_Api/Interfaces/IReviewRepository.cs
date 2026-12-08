using TechXpress_Api.DTOs.Review;
using TechXPress_Api.DTOs.Review;
using TechXPress_Api.Models;

namespace TechXPress_Api.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllAsync();
        Task<List<Review>> GetByProductIdAsync(int productId);
        Task<Review?> GetByIdAsync(int reviewId);
        Task<Review> CreateAsync(Review reviewModel);
        Task<Review?> UpdateAsync(int reviewId, UpdateReviewDTO updateDto);
        Task<Review?> DeleteAsync(int reviewId);
    }
}