using EcommerceApi.DTOs.Review;
using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcommerceApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        private int GetUserId() =>
            int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        private string GetUserRole() =>
        User.FindFirst(ClaimTypes.Role)!.Value;

        [Authorize]
        [HttpPost("Add-Review")]
        public async Task<IActionResult> AddReview([FromBody] ReviewDto request)
        {
            var res = await _reviewService.AddReviewAsync(GetUserId(), request);
            if (res == null)
            {
                return NotFound("Product not found.");
            }
            if (res == "You cannot review a product you haven't purchased.")
            {
                return BadRequest(res);
            }
            if (res == "You have already reviewed this product.")
            {
                return BadRequest(res);
            }
            return Ok(res);

        }

        [HttpGet("ProductReviews/{productId}")]
        public async Task<IActionResult> GetProductReviews(int productId)
        {
            var reviews = await _reviewService.GetProductReviewsAsync(productId);
            if (reviews == null)
            {
                return NotFound("No reviews found for this product.");
            }
            return Ok(reviews);
        }

        [Authorize]
        [HttpDelete("Delete-Review/{reviewId}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var res = await _reviewService.DeleteReviewAsync(GetUserId(), reviewId, GetUserRole());
            if (res == "Review not found.")
            {
                return NotFound(res);
            }
            if(res == "You are Not authorized to delete this review.")
            {
                return Forbid(res);
            }
            return Ok(res);
        }
    }
}
