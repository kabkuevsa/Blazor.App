using BlazorApp1.Models;

namespace BlazorApp1.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();

    // Отдаём список только для чтения, чтобы компоненты не могли случайно изменить его напрямую
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    // Событие, которое будет «сообщать» компонентам об изменении корзины
    public event Action? OnChange;

    public void AddItem(Product product)
    {
        var existing = _items.FirstOrDefault(x => x.Product.Id == product.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _items.Add(new CartItem { Product = product, Quantity = 1 });
        }
        NotifyStateChanged();
    }

    public void RemoveItem(int productId)
    {
        var item = _items.FirstOrDefault(x => x.Product.Id == productId);
        if (item != null)
        {
            _items.Remove(item);
            NotifyStateChanged();
        }
    }

    public decimal GetTotal() => _items.Sum(x => x.Product.Price * x.Quantity);

    public void Clear()
    {
        _items.Clear();
        NotifyStateChanged();
    }


    public void UpdateQuantity(int productId, int newQuantity)
    {
        var item = _items.FirstOrDefault(x => x.Product.Id == productId);
        if (item != null)
        {
            if (newQuantity <= 0)
                _items.Remove(item);
            else
                item.Quantity = newQuantity;

            NotifyStateChanged();
        }
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}