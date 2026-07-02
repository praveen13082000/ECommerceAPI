using EcommerceApi.DTOs.Product;
using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [Authorize]
        [HttpGet("Get-All-Products")]

        public async Task<IActionResult> GetAll()
        {
            var res = await _productService.GetAllProductsAsync();

            return Ok(res);
        }

        [Authorize]
        [HttpGet("Get-Products-ById")]
        public async Task<IActionResult> GetbyId(int id)
        {
            var res = await _productService.GetByIdProductAsync(id);
            if (res == null)
            {
                return BadRequest("Invalid Id");
            }

            return Ok(res);
        }

        [Authorize]
        [HttpGet("Get-Products-ByCategory")]
        public async Task<IActionResult> GetbyCategory(int categoryId)
        {
            var res = await _productService.GetbycategoryAsync(categoryId);
            if (res == null)
            {
                return BadRequest("Invalid Category Id");
            }
            return Ok(res);
        }

        [Authorize]
        [HttpGet("Search-By-Products")]
        public async Task<IActionResult> SearchProduct(string keyword)
        {
            var res = await _productService.SearchbyProductAsync(keyword);

            if (res == null)
            {
                return BadRequest("We dont have Entered product");
            }
            return Ok(res);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Create-Product")]
        public async Task<IActionResult> Create([FromBody] ProductsDto products)
        {
            var res = await _productService.CreateProductAsync(products);
            return Ok(res);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Update-Product/{id}")]

        public async Task<IActionResult> Update(int id, ProductsDto products)
        {
            var res = await _productService.UpdateProductAsync(id, products);
            return Ok(res);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete-Product/{id}")]
        
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _productService.DeleteProductAsync(id);
            if(res == null)
            {
                return BadRequest("Invalid product id");
            }
            return Ok(res);
        }
    }
}
