namespace MyOnlineShop.Models;

public class Testimonial
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int Stars { get; set; } = 5;
    public bool Featured { get; set; }
    public int SortOrder { get; set; }
}
