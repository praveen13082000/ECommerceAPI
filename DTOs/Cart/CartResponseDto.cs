namespace EcommerceApi.DTOs.Cart
{
    public class CartResponseDto
    {
        public int CartId { get; set; }
        public List<CartResponseItemDto> Items { get; set; } = new();

        public double TotalPrice { get; set; }
    }

    public class CartResponseItemDto
    {
        public int CartItemId{ get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double SubTotal { get; set; }

    }

}
