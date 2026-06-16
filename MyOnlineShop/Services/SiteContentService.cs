using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Data;
using MyOnlineShop.Models;

namespace MyOnlineShop.Services;

public class SiteContentService(AppDbContext db)
{
    public async Task<SiteSettings> GetSettingsAsync()
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
            await db.SaveChangesAsync();
        }
        return settings;
    }

    public async Task SaveSettingsAsync(SiteSettings settings)
    {
        db.SiteSettings.Update(settings);
        await db.SaveChangesAsync();
    }

    public async Task<List<Testimonial>> GetTestimonialsAsync() =>
        await db.Testimonials.OrderBy(t => t.SortOrder).ToListAsync();

    public async Task<Testimonial?> GetTestimonialAsync(int id) =>
        await db.Testimonials.FindAsync(id);

    public async Task SaveTestimonialAsync(Testimonial testimonial)
    {
        if (testimonial.Id == 0)
            db.Testimonials.Add(testimonial);
        else
            db.Testimonials.Update(testimonial);
        await db.SaveChangesAsync();
    }

    public async Task DeleteTestimonialAsync(int id)
    {
        var t = await db.Testimonials.FindAsync(id);
        if (t != null)
        {
            db.Testimonials.Remove(t);
            await db.SaveChangesAsync();
        }
    }
}
