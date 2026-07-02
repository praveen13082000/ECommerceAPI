using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces
{
    public interface IOrderService
    {
        Task<string> PlaceOrderAsync(int userid);
        Task<List<OrderResponseDto>> GetOrdersAsync(int userid);
        Task<OrderResponseDto> GetOrderByIdAsync(int userid,int orderid);
        Task<string> CancelOrderAsync(int userid,int orderid);

    }
}
