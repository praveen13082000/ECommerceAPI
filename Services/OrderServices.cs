using EcommerceApi.Database;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services
{
    public class OrderServices : IOrderService
    {
        private readonly ECommerceDb _context;
        public OrderServices(ECommerceDb context)
        {
            _context = context;
        }

        public async Task<string> CancelOrderAsync(int userid,int orderid)
        {
            var order = await _context.order.Include(u=>u.orderitem).
                ThenInclude(p=>p.Product).FirstOrDefaultAsync(o=>o.Id == orderid && o.Userid == userid);

            if(order == null)
            {
              return null;
            }
            if(order.Status == "Cancelled")
            {
                return "Order is already cancelled";
            }
            if(order.Status =="Confirmed")
            {
                return "Confirm Order Cannot be cancel";
            }

            foreach (var item in order.orderitem)
            {
                item.Product.Stock += item.Quantity;
            }

             order.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return "Order Cancelled Sucessfully";

        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(int userid, int orderid)
        {
            var order = await _context.order.Include(p => p.orderitem).
                ThenInclude(ci => ci.Product).FirstOrDefaultAsync(c => c.Id == orderid && c.Userid == userid);
            if (order == null)
            {
                return null;
            }

            return new OrderResponseDto
            {
                OrderId = order.Id,
                CreatedDate = order.CreatedAt,
                Status = order.Status,
                TotalAmount = order.TotalPrice,
                Items = order.orderitem.Select(o => new OrderItemResponseDto
                {
                    ProductName = o.Product.Name,
                    Quantity = o.Quantity,
                    UnitPrice = o.UnitPrice,
                    SubtotalAmount = o.UnitPrice * o.Quantity
                }).ToList(),
            };
        }

        public async Task<List<OrderResponseDto>> GetOrdersAsync(int userid)
        {
            var order = await _context.order.Include(p=> p.orderitem).ThenInclude(ci=>ci.Product).Where(c=>c.Userid == userid).ToListAsync();
            if(!order.Any())
            {
                return null;
            }

            return order.Select(ci=> new OrderResponseDto
            {
                OrderId = ci.Id,
                CreatedDate = ci.CreatedAt,
                Status = ci.Status,
                TotalAmount = ci.TotalPrice,
                Items = ci.orderitem.Select(o=> new OrderItemResponseDto
                {
                    ProductName = o.Product.Name,
                    Quantity = o.Quantity,
                    UnitPrice = o.UnitPrice,
                    SubtotalAmount =  o.UnitPrice * o.Quantity
                }).ToList(),
            }).ToList();
        }

        public async Task<string> PlaceOrderAsync(int userid)
        {
            var cart = await _context.Carts.Include(p=> p.CartItems).ThenInclude(ci=>ci.Product).FirstOrDefaultAsync(u=>u.userid == userid);
            if (cart == null)
            {
                return null;
            }

            foreach(var item in cart.CartItems)
            {
                if(item.Product.Stock < item.Quantity)
                {
                    return $"Insuffient Stock For{item.Product.Name}";
                }
            }

            var order = new Order
            {
                Userid = userid,
                TotalPrice = cart.CartItems.Sum(ci => ci.Product.Price * ci.Quantity),
                orderitem = cart.CartItems.Select(p => new OrderItem
                {
                    ProductId = p.Productid,
                    Quantity = p.Quantity,
                    UnitPrice = p.Product.Price

                }).ToList()

            };

            foreach(var item in cart.CartItems)
            {
                item.Product.Stock -= item.Quantity;
            }

            _context.Carts.Remove(cart);

            _context.order.Add(order);

            await _context.SaveChangesAsync();

            return $"Order Placed Successfully with Order Id {order.Id}";
        }
    }
}
