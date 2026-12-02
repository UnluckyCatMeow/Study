using System.Text.Json;
using FlowerShop.Models;

namespace FlowerShop.Services;

public class CartService(IHttpContextAccessor httpContextAccessor)
{
    private const string SessionKey = "Cart";

    private ISession Session => httpContextAccessor.HttpContext!.Session;
    public List<CartItem> GetItems()
    {
        var json = Session.GetString(SessionKey);
        if (json == null)
            return new List<CartItem>();

        return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    public void Add(int productId, int quantity = 1)
    {
        var items = GetItems();
        var item = items.FirstOrDefault(i => i.ProductId == productId);

        if (item == null)
            items.Add(new CartItem { ProductId = productId, Quantity = quantity });
        else
            item.Quantity += quantity;

        Save(items);
    }

    public void Update(int productId, int quantity)
    {
        var items = GetItems();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            return;

        if (quantity <= 0)
            items.Remove(item);
        else
            item.Quantity = quantity;

        Save(items);
    }

    public void Remove(int productId)
    {
        var items = GetItems();
        items.RemoveAll(i => i.ProductId == productId);
        Save(items);
    }

    public void Clear()
    {
        Session.Remove(SessionKey);
    }

    public int Count()
    {
        return GetItems().Sum(i => i.Quantity);
    }

    private void Save(List<CartItem> items)
    {
        Session.SetString(SessionKey, JsonSerializer.Serialize(items));
    }
}