namespace EcommerceApi.Models
{
    public class Category
    {
        public int id { get; set; }
        public string Name { get; set; }
        public ICollection<Products> products { get; set; } = new List<Products>();
    }
}
