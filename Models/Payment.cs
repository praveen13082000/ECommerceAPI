namespace EcommerceApi.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int Orderid { get; set; }
        public Order orders { get; set; }
        public string PaymentMethod { get; set; }=string.Empty;
        public string Status { get; set; } = "Pending";
        public double Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TransactionId { get; set; }
    }
}
