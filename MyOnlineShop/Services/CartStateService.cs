namespace MyOnlineShop.Services;

public class CartStateService
{
    public event Action? OnCartChanged;

    public void NotifyCartChanged() => OnCartChanged?.Invoke();
}
