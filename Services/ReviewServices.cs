using EcommerceApi.Database;
using EcommerceApi.DTOs.Review;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services
{
    public class ReviewServices : IReviewService
    {
        private readonly ECommerceDb _context;
        public ReviewServices(ECommerceDb context)
        {
            _context = context;
        }

        public async Task<string> AddReviewAsync(int userId, ReviewDto request)
        {
            var product = await _context.products.FindAsync(request.ProductId);
            if (product == null)
            {
                return null;
            }

            var haspurchased = await _context.orderItems.Include(oi=> oi.Order).
                AnyAsync(p => p.ProductId == request.ProductId
                && p.Order.Userid == userId && p.Order.Status == "Confirmed");

            if (!haspurchased)
            {
                return "You cannot review a product you haven't purchased.";
            }

            var existingReview = await _context.review
                .FirstOrDefaultAsync(r => r.ProductId == request.ProductId && r.UserId == userId);
            if (existingReview != null)
            {
                return "You have already reviewed this product.";
            }

            var review = new Review
            {
                UserId = userId,
                ProductId = request.ProductId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow
            };
            _context.review.Add(review);
            await _context.SaveChangesAsync();
            return "Review added successfully.";
        }

        public async Task<string> DeleteReviewAsync(int reviewId, int userId,string Role)
        {
            var review = await _context.review.FindAsync(reviewId);
            if (review == null)
            {
                return "Review not found.";
            }

            if (Role != "Admin" && review.UserId != userId)
            {
                return "You are Not authorized to delete this review.";
            }

            _context.review.Remove(review);
            await _context.SaveChangesAsync();
            return "Review deleted successfully.";
        }

        public async Task<List<ReviewResponseDto>> GetProductReviewsAsync(int productId)
        {
            var review = await _context.review
                .Where(r => r.ProductId == productId)
                .Select(r => new ReviewResponseDto
                {
                    ReviewId = r.Id,
                    UserEmail = r.user.Email,
                    ProductName = r.product.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            if (!review.Any())
            {
                return null;
            }
            return review;
        }
    }
}
