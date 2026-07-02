namespace EcommerceApi.DTOs
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }    
        public DateTime CreatedDate { get; set; }
        public string Status {  get; set; }
        public double TotalAmount  { get; set; }
        public List<OrderItemResponseDto> Items { get; set; } = new List<OrderItemResponseDto>();

    }

    public class OrderItemResponseDto
    { 
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double SubtotalAmount { get; set; }

    }

}
