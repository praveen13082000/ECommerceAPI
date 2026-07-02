using EcommerceApi.Database;
using EcommerceApi.DTOs.AdminDashBoard;
using EcommerceApi.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace EcommerceApi.Services
{
    public class AdminDashBoardServices : IAdminDashBoard
    {
        private readonly ECommerceDb _context;

        public AdminDashBoardServices(ECommerceDb context)
        {
            _context = context;
        }

        public async Task<AdminDashBoardDto> GetAdminDashBoardAsync()
        {
            var totalUsers = await _context.users.CountAsync();
            var totalProducts = await _context.products.CountAsync();
            var totalOrders = await _context.order.CountAsync();

            var totalRevenue = await _context.order.
                Where(o=> o.Status == "Confirmed")
                .SumAsync(o => o.TotalPrice);

            var pendingOrders = await _context.order
                .CountAsync(o => o.Status == "Pending");
            var confirmedOrders = await _context.order
                .CountAsync(o => o.Status == "Confirmed");
            var cancelledOrders = await _context.order
                .CountAsync(o => o.Status == "Cancelled");

            var lowstockProducts = await _context.products
                .Where(p=> p.Stock < 10)
                .Select(p => new LowStockProductDto
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    Stock = p.Stock
                }).ToListAsync();

            var topOrders = await _context.orderItems
                .Include(oi => oi.Product)
                .Include(o => o.Order)
                .Where(p=> p.Order.Status == "Confirmed")
                .GroupBy(o=> o.Product.Name)
                .Select(g => new TopSellingProductDto
                {
                    ProductName = g.Key,
                    TotalQuantitySold = g.Sum(o => o.Quantity),
                    TotalRevenue = g.Sum(o=> o.Quantity * o.UnitPrice)
                })
                .OrderByDescending(o => o.TotalQuantitySold)
                .Take(5)
                .ToListAsync();

            return new AdminDashBoardDto
            {
                TotalUsers = totalUsers,
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                PendingOrders = pendingOrders,
                ConfirmedOrders = confirmedOrders,
                CancelledOrders = cancelledOrders,
                LowStockProducts = lowstockProducts,
                TopSellingProducts = topOrders
            };
        }
    }
}
