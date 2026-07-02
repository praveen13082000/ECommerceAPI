using EcommerceApi.DTOs.Payment;

namespace EcommerceApi.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> IntiatePaymentAsync(int userid, PaymentDto request);
        Task<PaymentResponseDto> GetPaymentStatusAsync(int userid,int orderid);

    }
}
