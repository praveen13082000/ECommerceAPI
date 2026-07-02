namespace EcommerceApi.Models
{
    public class Cart
    {
        public int id { get; set; }
        public int userid { get; set; }
        public Users users { get; set; } = null!;
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
