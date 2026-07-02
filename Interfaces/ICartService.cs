using EcommerceApi.DTOs.Cart;

namespace EcommerceApi.Interfaces
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(int userid);
        Task<string> AddtoCartAsync(int userid, CartItemDto request);
        Task<string> UpdateQuantityCartAsync(int userid , int CartItemId, int quantity);
        Task<string> RemoveItemAsync(int userid,int cartItemid);
        Task<string> ClearCartAsync(int userid);




    }
}
