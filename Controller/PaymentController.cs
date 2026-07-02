using EcommerceApi.DTOs.Payment;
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
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpPost("initiate")]
        public async Task<IActionResult> IntiatePayment([FromBody] PaymentDto request)
        {
            var userId = GetUserId();
            var paymentResponse = await _paymentService.IntiatePaymentAsync(userId, request);
            if (paymentResponse == null)
            {
                return BadRequest(new { message = "Payment initiation failed. Please check the order details." });
            }
            return Ok(paymentResponse);
        }

        [HttpGet("status/{orderId}")]
        public async Task<IActionResult> GetPaymentStatus(int orderId)
        {
            var userId = GetUserId();
            var paymentResponse = await _paymentService.GetPaymentStatusAsync(userId, orderId);
            if (paymentResponse == null)
            {
                return NotFound(new { message = "Payment not found." });
            }
            return Ok(paymentResponse);
        }
    }
}
