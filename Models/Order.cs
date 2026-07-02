namespace EcommerceApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int Userid { get; set; }
        public Users Users { get; set; }  
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "Pending";
        public double TotalPrice { get; set; }

        public ICollection<OrderItem> orderitem { get; set; } = new List<OrderItem>();

    }
}
