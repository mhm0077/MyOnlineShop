namespace MyOnlineShop.Models;

public class PendingOrder
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Authority { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int AmountToman { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsProcessed { get; set; }
}
