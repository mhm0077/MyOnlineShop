using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyOnlineShop.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteContentAndTestimonials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeroBadge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroAccent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroPrimaryBtnText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroGhostBtnText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stat1Num = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stat1Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stat2Num = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stat2Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stat3Num = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stat3Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature1Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature1Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature1Sub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature2Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature2Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature2Sub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature3Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature3Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature3Sub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature4Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature4Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Feature4Sub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why1Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why1Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why1Desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why2Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why2Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why2Desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why3Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why3Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Why3Desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CtaTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CtaDesc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Testimonials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Featured = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimonials", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(5830));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6868));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6872));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6874));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6876));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6878));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 16, 14, 2, 8, 823, DateTimeKind.Utc).AddTicks(6892));

            migrationBuilder.InsertData(
                table: "SiteSettings",
                columns: new[] { "Id", "CtaDesc", "CtaTitle", "Feature1Icon", "Feature1Sub", "Feature1Title", "Feature2Icon", "Feature2Sub", "Feature2Title", "Feature3Icon", "Feature3Sub", "Feature3Title", "Feature4Icon", "Feature4Sub", "Feature4Title", "HeroAccent", "HeroBadge", "HeroDesc", "HeroGhostBtnText", "HeroPrimaryBtnText", "HeroTitle", "Stat1Label", "Stat1Num", "Stat2Label", "Stat2Num", "Stat3Label", "Stat3Num", "Why1Desc", "Why1Icon", "Why1Title", "Why2Desc", "Why2Icon", "Why2Title", "Why3Desc", "Why3Icon", "Why3Title" },
                values: new object[] { 1, "همین حالا ثبت‌نام کنید و از ۱۰٪ تخفیف روی اولین سفارش بهره‌مند شوید", "اولین خرید خود را با تخفیف ویژه تجربه کنید", "bi-truck", "سراسر کشور", "ارسال سریع", "bi-shield-check", "تمامی کالاها", "ضمانت اصالت", "bi-arrow-return-left", "بدون دردسر", "بازگشت ۷ روزه", "bi-headset", "همیشه در کنارتان", "پشتیبانی ۲۴/۷", "تجربه‌ای متفاوت", "تازه‌ترین محصولات آماده ارسالند", "بهترین برندها، قیمت منصفانه، ارسال سریع به سراسر کشور", "محصولات جدید", "شروع خرید", "خرید هوشمند،", "محصول", "+۵۰۰", "مشتری راضی", "+۲k", "ضمانت بازگشت", "۷ روز", "سفارش‌ها در کمتر از ۲۴ ساعت پردازش و ارسال می‌شوند", "bi-lightning-charge-fill", "پردازش سریع", "تمام محصولات دارای گارانتی اصالت هستند یا پول شما برمی‌گردد", "bi-patch-check-fill", "کالای اصل", "تیم پشتیبانی ما هر روز هفته پاسخگوی سوال‌های شماست", "bi-chat-dots-fill", "پشتیبانی واقعی" });

            migrationBuilder.InsertData(
                table: "Testimonials",
                columns: new[] { "Id", "Featured", "Name", "Role", "SortOrder", "Stars", "Text" },
                values: new object[,]
                {
                    { 1, false, "سارا محمدی", "خریدار هدفون پرو", 1, 5, "هدفونم رو از اینجا خریدم، کیفیت بی‌نظیره. ارسال هم خیلی سریع بود. قطعاً دوباره خرید می‌کنم." },
                    { 2, true, "علی رضایی", "خریدار ساعت هوشمند", 2, 5, "ساعت هوشمندی که خریدم دقیقاً همونی بود که توی سایت دیده بودم. بسته‌بندی عالی، کالای اصل." },
                    { 3, false, "مریم کریمی", "مشتری دائمی", 3, 4, "پشتیبانی خوبی دارن. وقتی سوال داشتم سریع جواب دادن و مشکلم حل شد." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropTable(
                name: "Testimonials");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(2134));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3190));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3194));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3196));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3198));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3199));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3201));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 13, 7, 13, 51, 465, DateTimeKind.Utc).AddTicks(3203));
        }
    }
}
