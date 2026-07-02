using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Review
{
    public class ReviewDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 5 ,ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [Required]
        public string Comment { get; set; } = string.Empty;
    }
}
