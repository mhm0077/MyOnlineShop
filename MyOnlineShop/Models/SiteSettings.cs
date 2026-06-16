namespace MyOnlineShop.Models;

public class SiteSettings
{
    public int Id { get; set; }

    // Hero
    public string HeroBadge { get; set; } = "تازه‌ترین محصولات آماده ارسالند";
    public string HeroTitle { get; set; } = "خرید هوشمند،";
    public string HeroAccent { get; set; } = "تجربه‌ای متفاوت";
    public string HeroDesc { get; set; } = "بهترین برندها، قیمت منصفانه، ارسال سریع به سراسر کشور";
    public string HeroPrimaryBtnText { get; set; } = "شروع خرید";
    public string HeroGhostBtnText { get; set; } = "محصولات جدید";

    public string Stat1Num { get; set; } = "+۵۰۰";
    public string Stat1Label { get; set; } = "محصول";
    public string Stat2Num { get; set; } = "+۲k";
    public string Stat2Label { get; set; } = "مشتری راضی";
    public string Stat3Num { get; set; } = "۷ روز";
    public string Stat3Label { get; set; } = "ضمانت بازگشت";

    // Features strip
    public string Feature1Icon { get; set; } = "bi-truck";
    public string Feature1Title { get; set; } = "ارسال سریع";
    public string Feature1Sub { get; set; } = "سراسر کشور";
    public string Feature2Icon { get; set; } = "bi-shield-check";
    public string Feature2Title { get; set; } = "ضمانت اصالت";
    public string Feature2Sub { get; set; } = "تمامی کالاها";
    public string Feature3Icon { get; set; } = "bi-arrow-return-left";
    public string Feature3Title { get; set; } = "بازگشت ۷ روزه";
    public string Feature3Sub { get; set; } = "بدون دردسر";
    public string Feature4Icon { get; set; } = "bi-headset";
    public string Feature4Title { get; set; } = "پشتیبانی ۲۴/۷";
    public string Feature4Sub { get; set; } = "همیشه در کنارتان";

    // Why us
    public string Why1Icon { get; set; } = "bi-lightning-charge-fill";
    public string Why1Title { get; set; } = "پردازش سریع";
    public string Why1Desc { get; set; } = "سفارش‌ها در کمتر از ۲۴ ساعت پردازش و ارسال می‌شوند";
    public string Why2Icon { get; set; } = "bi-patch-check-fill";
    public string Why2Title { get; set; } = "کالای اصل";
    public string Why2Desc { get; set; } = "تمام محصولات دارای گارانتی اصالت هستند یا پول شما برمی‌گردد";
    public string Why3Icon { get; set; } = "bi-chat-dots-fill";
    public string Why3Title { get; set; } = "پشتیبانی واقعی";
    public string Why3Desc { get; set; } = "تیم پشتیبانی ما هر روز هفته پاسخگوی سوال‌های شماست";

    // CTA banner
    public string CtaTitle { get; set; } = "اولین خرید خود را با تخفیف ویژه تجربه کنید";
    public string CtaDesc { get; set; } = "همین حالا ثبت‌نام کنید و از ۱۰٪ تخفیف روی اولین سفارش بهره‌مند شوید";
}
