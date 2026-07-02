using EcommerceApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminDashBoardController : ControllerBase
    {
        private readonly IAdminDashBoard _adminDashBoard;

        public AdminDashBoardController(IAdminDashBoard adminDashBoard)
        {
            _adminDashBoard = adminDashBoard;
        }

        [HttpGet("Dashboard")]
        public async Task<IActionResult> GetAdminDashBoard()
        {
            var dashboardData = await _adminDashBoard.GetAdminDashBoardAsync();
            return Ok(dashboardData);
        }
    }
}
