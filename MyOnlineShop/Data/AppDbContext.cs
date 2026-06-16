using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Models;

namespace MyOnlineShop.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<PendingOrder> PendingOrders => Set<PendingOrder>();
    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "پوشاک", Description = "انواع لباس و پوشاک" },
            new Category { Id = 2, Name = "الکترونیک", Description = "لوازم الکترونیکی" },
            new Category { Id = 3, Name = "خانه و آشپزخانه", Description = "لوازم خانگی" }
        );

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "هدفون بی‌سیم پرو", Description = "هدفون حرفه‌ای با کیفیت صدای عالی و باتری ۳۰ ساعته", Price = 1_850_000, Stock = 25, CategoryId = 2, ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 2, Name = "ساعت هوشمند اسپورت", Description = "ساعت هوشمند ضدآب با صفحه AMOLED و ردیاب سلامتی", Price = 3_200_000, Stock = 15, CategoryId = 2, ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 3, Name = "تی‌شرت کتان مردانه", Description = "تی‌شرت ۱۰۰٪ پنبه با طراحی مدرن، مناسب برای روزهای گرم", Price = 320_000, Stock = 50, CategoryId = 1, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 4, Name = "کیف چرم دست‌دوز", Description = "کیف زنانه از چرم طبیعی با طراحی ایرانی و دوخت دست", Price = 980_000, Stock = 12, CategoryId = 1, ImageUrl = "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 5, Name = "ماگ سرامیکی طرح‌دار", Description = "ماگ دوجداره با طرح‌های اکسکلوسیو، ظرفیت ۴۰۰ میلی‌لیتر", Price = 185_000, Stock = 80, CategoryId = 3, ImageUrl = "https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 6, Name = "اسپیکر بلوتوث مینیمال", Description = "اسپیکر قابل حمل با صدای ۳۶۰ درجه و باتری ۱۲ ساعته", Price = 1_150_000, Stock = 30, CategoryId = 2, ImageUrl = "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 7, Name = "ست ملحفه نخ بلند", Description = "ملحفه ۲۰۰ رشته نخ بلند مصری، نرم و بادوام", Price = 650_000, Stock = 20, CategoryId = 3, ImageUrl = "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=400&q=80", IsActive = true, CreatedAt = seedDate },
            new Product { Id = 8, Name = "عینک آفتابی UV400", Description = "عینک آفتابی با فریم فلزی سبک و لنز پلاریزه UV400", Price = 420_000, Stock = 35, CategoryId = 1, ImageUrl = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=400&q=80", IsActive = true, CreatedAt = seedDate }
        );

        builder.Entity<SiteSettings>().HasData(new SiteSettings { Id = 1 });

        builder.Entity<Testimonial>().HasData(
            new Testimonial { Id = 1, Name = "سارا محمدی", Role = "خریدار هدفون پرو", Text = "هدفونم رو از اینجا خریدم، کیفیت بی‌نظیره. ارسال هم خیلی سریع بود. قطعاً دوباره خرید می‌کنم.", Stars = 5, Featured = false, SortOrder = 1 },
            new Testimonial { Id = 2, Name = "علی رضایی", Role = "خریدار ساعت هوشمند", Text = "ساعت هوشمندی که خریدم دقیقاً همونی بود که توی سایت دیده بودم. بسته‌بندی عالی، کالای اصل.", Stars = 5, Featured = true, SortOrder = 2 },
            new Testimonial { Id = 3, Name = "مریم کریمی", Role = "مشتری دائمی", Text = "پشتیبانی خوبی دارن. وقتی سوال داشتم سریع جواب دادن و مشکلم حل شد.", Stars = 4, Featured = false, SortOrder = 3 }
        );
    }
}
