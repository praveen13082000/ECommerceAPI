using EcommerceApi.Database;
using EcommerceApi.DTOs.Product;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services
{
    public class ProductServices : IProductService
    {
        private readonly ECommerceDb _context;

        public ProductServices(ECommerceDb context)
        {
            _context = context;
        }

        public async Task<string> CreateProductAsync(ProductsDto request)
        {
            var product = new Products
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                CategoryId = request.Categoryid
            };
            await _context.products.AddAsync(product);
            await _context.SaveChangesAsync();

            return "Created Successfully";

        }

        public async Task<string> DeleteProductAsync(int id)
        {
            var product = await _context.products.FindAsync(id);
            if (product == null)
            {
                return null;
            }

            _context.products.Remove(product);
            await _context.SaveChangesAsync();
            return "Delted Successfully";
        }

        public async Task<List<ProductResponsedto>> GetAllProductsAsync()
        {
            return await _context.products.Select(p => new ProductResponsedto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price= p.Price,
                stock = p.Stock,
                CategoryName = p.Category.Name
            }).ToListAsync();
            
        }

        public async Task<List<ProductResponsedto>> GetbycategoryAsync(int Categoryid)
        {
            var res = await _context.products.Where(p => p.CategoryId == Categoryid).Select(
                p => new ProductResponsedto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    stock = p.Stock,
                    CategoryName = p.Category.Name
                }).ToListAsync();
            
            if(!res.Any()) { return null; }
            return res;
        }

        public async Task<ProductResponsedto> GetByIdProductAsync(int id)
        {
            var product = await _context.products.Include(p=> p.Category).FirstOrDefaultAsync(p=>p.Id == id);
            if(product == null) { return null; }
            return new ProductResponsedto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                stock = product.Stock,
                CategoryName = product.Category.Name
            };
        }

        public async Task<List<ProductResponsedto>> SearchbyProductAsync(string keyword)
        {
            var res = await _context.products.Where(p => p.Name.ToLower().Contains(keyword.ToLower())).
                Select(p => new ProductResponsedto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    stock = p.Stock,
                    CategoryName = p.Category.Name
                }).ToListAsync();

            if(!res.Any())
            { 
                return null;
            }
            return res;
            
        }

        public async Task<string> UpdateProductAsync(int id, ProductsDto request)
        {
            var product = _context.products.FirstOrDefault(p => p.Id == id);
            if(product == null)
            { 
                return "Invalid Product id"; 
            }
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Stock = request.Stock;
            product.CategoryId = request.Categoryid;

            await _context.SaveChangesAsync();
            return "Updated Successfully";
        }
    }
}
