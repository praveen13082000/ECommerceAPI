using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Cart
{
    public class CartItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue,ErrorMessage ="Quantity must be atleast one")]
        public int Quantity { get; set; } = 0;

    }
}
