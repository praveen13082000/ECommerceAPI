namespace EcommerceApi.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public Cart Cart {  get; set; }
        public int Productid { get; set; }
        public Products Product { get; set; }
        public int Quantity { get; set; }
    }
}
