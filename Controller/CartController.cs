using EcommerceApi.DTOs.Cart;
using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcommerceApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [Authorize]
        [HttpGet("Show-Cart")]
        public async Task<IActionResult> GetCart()
        {
            var res = await _cartService.GetCartAsync(GetUserId());
            if (res == null)
            {
                return NotFound("Cart is Empty");
            }
            return Ok(res);
        }

        [Authorize]
        [HttpPost("Add-To-cart")]

        public async Task<IActionResult> AddCart([FromBody] CartItemDto request)
        {
            var res = await _cartService.AddtoCartAsync(GetUserId(), request);
            if (res == "Product Not Found")
            {
                return NotFound(res);
            }
            return Ok(res);
        }

        [Authorize]
        [HttpPut("Update-Quantity")]

        public async Task<IActionResult> Update(int cartitemid, int Quantity)
        {
            var res = await _cartService.UpdateQuantityCartAsync(GetUserId(), cartitemid, Quantity);
            if (res == "Cart Not Found" || res == "Product Not Found in Cart")
            {
                return BadRequest(res);
            }
            return Ok(res);
        }

        [Authorize]
        [HttpDelete("Remove-Item")]

        public async Task<IActionResult> RemoveItem(int cartitemid)
        {
            var res = await _cartService.RemoveItemAsync(GetUserId(), cartitemid);
            if (res == "Cart Not Found" || res == "Product Not Found in Cart")
            {
                return BadRequest(res);
            }
            return Ok(res);
        }

        [Authorize]
        [HttpDelete("Clear-Cart")]

        public async Task<IActionResult> Clearcart()
        {
            var res = await _cartService.ClearCartAsync(GetUserId());
            if(res =="Cart Not Found")
            {
                return BadRequest(res);
            }
            return Ok(res);
        }
    }
}
