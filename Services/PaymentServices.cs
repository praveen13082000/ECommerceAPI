using EcommerceApi.Database;
using EcommerceApi.DTOs.Payment;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services
{
    public class PaymentServices : IPaymentService
    {
        private readonly ECommerceDb _context;

        public PaymentServices(ECommerceDb context)
        {
            _context = context;
        }

        public async Task<PaymentResponseDto> GetPaymentStatusAsync(int userid, int orderid)
        {
            var payment = await _context.payment.Include(p => p.orders).
                FirstOrDefaultAsync(p => p.Orderid == orderid && p.orders.Userid == userid);
            if (payment == null)
            {
                return null;
            }
            return new PaymentResponseDto
            {
                PaymentId = payment.Id,
                OrderId = payment.Orderid,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentMethod = payment.PaymentMethod,
                TransactionId = payment.TransactionId,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<PaymentResponseDto> IntiatePaymentAsync(int userid, PaymentDto request)
        {
            var order = await _context.order.FirstOrDefaultAsync(o=>o.Id == request.OrderId && o.Userid == userid);
            if (order == null)
            {
                return null;
            }
            if (order.Status == "Cancelled")
            {
                return null;
            }

            var existingPayment = await _context.payment.FirstOrDefaultAsync(p=> p.Id == request.OrderId);

            if (existingPayment != null && existingPayment.Status == "Success")
            {
                return new PaymentResponseDto
                { 
                    PaymentId = existingPayment.Id,
                    OrderId = existingPayment.Orderid,
                    Amount = existingPayment.Amount,
                    Status = existingPayment.Status,
                    PaymentMethod = existingPayment.PaymentMethod,
                    TransactionId = existingPayment.TransactionId,
                    CreatedAt = existingPayment.CreatedAt
                };
            }

            var payment = new Payment
            { 
                Orderid = request.OrderId,
                PaymentMethod = request.PaymentMethod,
                Amount = order.TotalPrice,
                Status = "Success",
                TransactionId = "TXN" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()
            };

            await _context.payment.AddAsync(payment);

            order.Status = "Confirmed";

            await _context.SaveChangesAsync();

            return new PaymentResponseDto
            {
                PaymentId = payment.Id,
                OrderId = payment.Orderid,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentMethod = payment.PaymentMethod,
                TransactionId = payment.TransactionId,
                CreatedAt = payment.CreatedAt

            };
        

        }
    }
}
