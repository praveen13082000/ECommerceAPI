using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Payment
{
    public class PaymentDto
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}
