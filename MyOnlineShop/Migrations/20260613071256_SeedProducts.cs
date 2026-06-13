using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyOnlineShop.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(6099), "هدفون حرفه‌ای با کیفیت صدای عالی و باتری ۳۰ ساعته", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&q=80", true, "هدفون بی‌سیم پرو", 1850000m, 25 },
                    { 2, 2, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7155), "ساعت هوشمند ضدآب با صفحه AMOLED و ردیاب سلامتی", "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400&q=80", true, "ساعت هوشمند اسپورت", 3200000m, 15 },
                    { 3, 1, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7169), "تی‌شرت ۱۰۰٪ پنبه با طراحی مدرن، مناسب برای روزهای گرم", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400&q=80", true, "تی‌شرت کتان مردانه", 320000m, 50 },
                    { 4, 1, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7171), "کیف زنانه از چرم طبیعی با طراحی ایرانی و دوخت دست", "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=400&q=80", true, "کیف چرم دست‌دوز", 980000m, 12 },
                    { 5, 3, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7173), "ماگ دوجداره با طرح‌های اکسکلوسیو، ظرفیت ۴۰۰ میلی‌لیتر", "https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?w=400&q=80", true, "ماگ سرامیکی طرح‌دار", 185000m, 80 },
                    { 6, 2, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7175), "اسپیکر قابل حمل با صدای ۳۶۰ درجه و باتری ۱۲ ساعته", "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=400&q=80", true, "اسپیکر بلوتوث مینیمال", 1150000m, 30 },
                    { 7, 3, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7177), "ملحفه ۲۰۰ رشته نخ بلند مصری، نرم و بادوام", "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=400&q=80", true, "ست ملحفه نخ بلند", 650000m, 20 },
                    { 8, 1, new DateTime(2026, 6, 13, 7, 12, 55, 834, DateTimeKind.Utc).AddTicks(7179), "عینک آفتابی با فریم فلزی سبک و لنز پلاریزه UV400", "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=400&q=80", true, "عینک آفتابی UV400", 420000m, 35 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
