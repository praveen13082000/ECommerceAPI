namespace EcommerceApi.DTOs.Review
{
    public class ReviewResponseDto
    {
        public int ReviewId { get; set; }
        public string UserEmail { get; set; }
        public string ProductName { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
