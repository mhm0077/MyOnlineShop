using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Data;
using MyOnlineShop.Models;

namespace MyOnlineShop.Services;

public class CartService(AppDbContext db)
{
    public async Task<List<CartItem>> GetCartAsync(string userId) =>
        await db.CartItems
            .Include(c => c.Product).ThenInclude(p => p.Category)
            .Where(c => c.UserId == userId)
            .ToListAsync();

    public async Task<(bool Success, string? Error)> AddToCartAsync(string userId, int productId, int quantity = 1)
    {
        var product = await db.Products.FindAsync(productId);
        if (product == null || !product.IsActive)
            return (false, "محصول یافت نشد.");

        var existing = await db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        var currentQty = existing?.Quantity ?? 0;
        var newQty = currentQty + quantity;

        if (newQty > product.Stock)
            return (false, $"حداکثر {product.Stock} عدد از این محصول موجود است. در سبد شما {currentQty} عدد وجود دارد.");

        if (existing != null)
            existing.Quantity = newQty;
        else
            db.CartItems.Add(new CartItem { UserId = userId, ProductId = productId, Quantity = quantity });

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateQuantityAsync(int cartItemId, int quantity)
    {
        var item = await db.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == cartItemId);
        if (item == null) return (false, "آیتم یافت نشد.");

        if (quantity <= 0)
        {
            db.CartItems.Remove(item);
            await db.SaveChangesAsync();
            return (true, null);
        }

        if (quantity > item.Product.Stock)
            return (false, $"حداکثر {item.Product.Stock} عدد موجود است.");

        item.Quantity = quantity;
        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task RemoveFromCartAsync(int cartItemId)
    {
        var item = await db.CartItems.FindAsync(cartItemId);
        if (item != null)
        {
            db.CartItems.Remove(item);
            await db.SaveChangesAsync();
        }
    }

    public async Task<int> GetCartCountAsync(string userId) =>
        await db.CartItems.Where(c => c.UserId == userId).SumAsync(c => c.Quantity);

    public async Task ClearCartAsync(string userId)
    {
        var items = db.CartItems.Where(c => c.UserId == userId);
        db.CartItems.RemoveRange(items);
        await db.SaveChangesAsync();
    }

    // اعتبارسنجی موجودی قبل از پرداخت
    public async Task<List<string>> ValidateStockAsync(string userId)
    {
        var items = await db.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var errors = new List<string>();
        foreach (var item in items)
        {
            if (!item.Product.IsActive)
                errors.Add($"محصول «{item.Product.Name}» دیگر موجود نیست.");
            else if (item.Quantity > item.Product.Stock)
                errors.Add($"«{item.Product.Name}»: فقط {item.Product.Stock} عدد موجود است (شما {item.Quantity} عدد انتخاب کرده‌اید).");
        }
        return errors;
    }
}
