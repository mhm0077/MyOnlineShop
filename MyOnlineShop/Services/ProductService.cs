using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Data;
using MyOnlineShop.Models;

namespace MyOnlineShop.Services;

public class ProductService(AppDbContext db)
{
    public async Task<List<Product>> GetAllAsync(int? categoryId = null, string? search = null)
    {
        var query = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive);

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Description!.Contains(search));

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id) =>
        await db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Category>> GetCategoriesAsync() =>
        await db.Categories.ToListAsync();

    public async Task AddAsync(Product product)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product != null)
        {
            product.IsActive = false;
            await db.SaveChangesAsync();
        }
    }
}
