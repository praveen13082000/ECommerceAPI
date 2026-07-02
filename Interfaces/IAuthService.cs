using EcommerceApi.DTOs;
using EcommerceApi.Models;

namespace EcommerceApi.Interfaces
{
    public interface IAuthService
    {
        Task<Users> RegisterAsync(RegisterDto request);

        Task<RefResponseDto> LoginUserAsync(RegisterDto request);

        Task<RefResponseDto> RefreshTokenAsync(RefreshTokenDto request);
    }
}
