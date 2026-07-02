using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcommerceApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet("My-Order")]
        
        public async Task<IActionResult> GetOrder()
        {
            var res = await _orderService.GetOrdersAsync(GetUserId());
            if (res == null)
            {
                return NotFound("You have not Ordered Yet!");
            }
            return Ok(res);
        }


        [HttpPut("Place-Order")]

        public async Task<IActionResult> PlaceOrder()
        {
            var res = await _orderService.PlaceOrderAsync(GetUserId());
            if (res == null)
            {
                return BadRequest("Your Cart is Empty");
            }
            return Ok(res);
        }

        [HttpGet("Get-Order-byId")]

        public async Task<IActionResult> GetOrderbyId(int orderid)
        {
            var res = await _orderService.GetOrderByIdAsync(GetUserId(), orderid);
            if(res == null)
            {
                return NotFound("Oeder does not exist");
            }
            return Ok(res);
        }

        [HttpPut("cancel-Order")]

        public async Task<IActionResult> CancelOrder(int orderid)
        {
            var res = await _orderService.CancelOrderAsync(GetUserId(), orderid);

            if (res == null)
            {
                return NotFound("Order Not Found");
            }
            if (res.Contains("Cannot") || res.Contains("already"))
            {
                return BadRequest(res);
            }
            return Ok(res);
        }
    }
}

