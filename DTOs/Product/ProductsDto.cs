using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Product
{
    public class ProductsDto
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0.01,double.MaxValue,ErrorMessage ="Price must be greater than zero") ]
        public double Price { get; set; }

        [Required]
        [Range(0,int.MaxValue,ErrorMessage ="Stock should not be negative")]
        public int Stock { get; set; }

        [Required]
        public int Categoryid { get; set; }


    }
}
