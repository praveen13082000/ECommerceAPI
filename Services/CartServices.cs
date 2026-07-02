using EcommerceApi.Database;
using EcommerceApi.DTOs.Cart;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services
{
    public class CartServices : ICartService
    {
        private readonly ECommerceDb _context;

        public CartServices(ECommerceDb context)
        {
            _context = context;
        }
        public async Task<string> AddtoCartAsync(int userid, CartItemDto request)
        {
            var user = await _context.products.FindAsync(request.ProductId);
            if (user == null)
            {
                return "Product Not Found";
            }

            if (user.Stock < request.Quantity)
            {
                return $"Only {user.Stock} is available now";
            }

            var cart = await _context.Carts.Include(p => p.CartItems).FirstOrDefaultAsync(u => u.userid == userid);

            if (cart == null)
            {
                cart = new Cart()
                { userid = userid };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var existing = cart.CartItems.FirstOrDefault(p=>p.Productid == request.ProductId);
            if (existing != null)
            {
                existing.Quantity += request.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem()
                {
                    CartId = cart.id,
                    Productid = request.ProductId,
                    Quantity = request.Quantity,
                });
            }
            await _context.SaveChangesAsync();
            return "Item added to cart succesfully";
        }

        public async Task<string> ClearCartAsync(int userid)
        {
            var cart = await _context.Carts.Include(p => p.CartItems).FirstOrDefaultAsync(p => p.userid == userid);
            if (cart == null)
            {
                return "Cart Not Found";
            }

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return "Cart cleared Successfully";
        }

        public async Task<CartResponseDto> GetCartAsync(int userid)
        {
            var cart = await _context.Carts
                .Include(p => p.CartItems)
                 .ThenInclude(pi => pi.Product)
                  .FirstOrDefaultAsync(p=>p.userid == userid);

            if(cart == null)
            {
                return null;
            }

            var result = new CartResponseDto()
            {
                CartId = cart.userid,
                Items = cart.CartItems.Select(u => new CartResponseItemDto()
                {
                    CartItemId = u.Id,
                    ProductName = u.Product.Name,
                    Price = u.Product.Price,
                    Quantity = u.Quantity,
                    SubTotal = u.Product.Price * u.Quantity
                }).ToList(),
                TotalPrice = cart.CartItems.Sum(u => u.Product.Price * u.Quantity)

            };

            return result;
        }

        public async Task<string> RemoveItemAsync(int userid, int cartItemid)
        {
            var cart = await _context.Carts.Include(p => p.CartItems).FirstOrDefaultAsync(p => p.userid == userid);
            if (cart == null)
            {
                return "Cart Not Found";
            }

            var item = cart.CartItems.FirstOrDefault(p => p.Id == cartItemid);
            if (item == null)
            {
                return "Product Not Found in Cart";

            }
            cart.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return "Removed Succcessfully";
        }
        public async Task<string> UpdateQuantityCartAsync(int userid, int CartItemId, int quantity)
        {
            var cart = await _context.Carts.Include(p => p.CartItems).FirstOrDefaultAsync(p=>p.userid == userid);
            if(cart == null)
            {
                return "Cart Not Found";
            }

            var item = cart.CartItems.FirstOrDefault(p => p.Id == CartItemId);
            if (item == null)
            {
                return "Product Not Found in Cart";
            }

            if(quantity < 1)
            {
                cart.CartItems.Remove(item);
                await _context.SaveChangesAsync();
                return "Item removed From cart";
            }
            else
            {
                item.Quantity = quantity;
                await _context.SaveChangesAsync();
                return "Updated Successfully";
            }

        }
    }
}
