namespace EcommerceApi.DTOs.Product
{
    public class ProductResponsedto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string  Description { get; set; }
        public double Price { get; set; }
        public int stock { get; set; }
        public string CategoryName { get; set; }
    }
}
