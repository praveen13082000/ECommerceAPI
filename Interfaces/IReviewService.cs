using EcommerceApi.DTOs.Review;

namespace EcommerceApi.Interfaces
{
    public interface IReviewService
    {
        Task<string> AddReviewAsync(int userId, ReviewDto request);
        Task<List<ReviewResponseDto>> GetProductReviewsAsync(int productId);
        Task<string> DeleteReviewAsync(int reviewId, int userId, string Role);
    }
}
