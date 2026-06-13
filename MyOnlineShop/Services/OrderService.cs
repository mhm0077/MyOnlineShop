using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Data;
using MyOnlineShop.Models;

namespace MyOnlineShop.Services;

public class OrderService(AppDbContext db, CartService cartService)
{
    public async Task<Order?> PlaceOrderAsync(string userId, string shippingAddress, string? notes = null)
    {
        var cartItems = await cartService.GetCartAsync(userId);
        if (!cartItems.Any()) return null;

        var order = new Order
        {
            UserId = userId,
            ShippingAddress = shippingAddress,
            Notes = notes,
            TotalAmount = cartItems.Sum(c => c.Product.Price * c.Quantity),
            OrderItems = cartItems.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                UnitPrice = c.Product.Price
            }).ToList()
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await cartService.ClearCartAsync(userId);
        return order;
    }

    public async Task<List<Order>> GetUserOrdersAsync(string userId) =>
        await db.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task<Order?> GetOrderByIdAsync(int id) =>
        await db.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task UpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = await db.Orders.FindAsync(orderId);
        if (order != null)
        {
            order.Status = status;
            await db.SaveChangesAsync();
        }
    }
}
