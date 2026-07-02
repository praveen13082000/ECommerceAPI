using EcommerceApi.DTOs.Product;

namespace EcommerceApi.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponsedto>> GetAllProductsAsync();
        Task<ProductResponsedto>GetByIdProductAsync(int id);
        Task<List<ProductResponsedto>> SearchbyProductAsync(string keyword);
        Task<List<ProductResponsedto>> GetbycategoryAsync(int Categoryid);
        Task<string> CreateProductAsync(ProductsDto request);
        Task<string> UpdateProductAsync(int id, ProductsDto request);
        Task<string> DeleteProductAsync(int id);

    }
}
