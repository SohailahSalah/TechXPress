using TechXpress_Api.DTOs.Review;
using TechXPress_Api.DTOs.Review;
using TechXPress_Api.Models;

namespace TechXPress_Api.Mappers
{
    public static class ReviewMappers
    {
        public static ReviewDTO ToReviewDto(this Review reviewModel)
        {
            return new ReviewDTO
            {
                ReviewID = reviewModel.ReviewID,
                UserID = reviewModel.UserID,
                UserName = reviewModel.User?.Name,
                ProductID = reviewModel.ProductID,
                Rating = reviewModel.Rating,
                Comment = reviewModel.Comment,
                CreatedAt = reviewModel.CreatedAt
            };
        }

        public static Review ToReviewFromCreateDto(this CreateReviewDTO reviewDto)
        {
            return new Review
            {
                UserID = reviewDto.UserID,
                ProductID = reviewDto.ProductID,
                Rating = reviewDto.Rating,
                Comment = reviewDto.Comment
            };
        }
    }
}