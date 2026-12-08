using Microsoft.EntityFrameworkCore;
using TechXpress_Api.DTOs.Review;
using TechXPress_Api.Data;

using TechXPress_Api.Interfaces;
using TechXPress_Api.Models;

namespace TechXPress_Api.Repository
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ApplicationDbContext _context;

        public ReviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetAllAsync()
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByProductIdAsync(int productId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                .Where(r => r.ProductID == productId)
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int reviewId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                .FirstOrDefaultAsync(r => r.ReviewID == reviewId);
        }

        public async Task<Review> CreateAsync(Review reviewModel)
        {
            

            await _context.Reviews.AddAsync(reviewModel);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(reviewModel.ReviewID) ?? reviewModel;
        }

        public async Task<Review?> UpdateAsync(int reviewId, UpdateReviewDTO updateDto)
        {
            var review = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                .FirstOrDefaultAsync(r => r.ReviewID == reviewId);

            if (review == null)
                return null;

            review.Rating = updateDto.Rating;
            review.Comment = updateDto.Comment;
            

            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<Review?> DeleteAsync(int reviewId)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null)
                return null;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return review;
        }

        
    }
}