using EcommerceApi.DTOs.AdminDashBoard;

namespace EcommerceApi.Interfaces
{
    public interface IAdminDashBoard
    {
        Task<AdminDashBoardDto> GetAdminDashBoardAsync();
    }
}
