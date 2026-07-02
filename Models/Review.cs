using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Users user { get; set; }
        public int ProductId { get; set; }
        public Products product { get; set; }

        [Range(1,5)]
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
