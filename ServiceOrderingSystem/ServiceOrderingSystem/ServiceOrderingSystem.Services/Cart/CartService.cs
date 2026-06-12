using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace ServiceOrderingSystem.Services.Cart;

// ─── DTO ────────────────────────────────────────────────────────────────────

public class CartItem
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public List<int> SelectedOptionIds { get; set; } = new();
    public decimal TotalPrice => Quantity * UnitPrice;
}

public class CartDto
{
    public List<CartItem> Items { get; set; } = new();
    public decimal Subtotal => Items.Sum(i => i.TotalPrice);
    public decimal Tax => Math.Round(Subtotal * 0.20m, 2); // 20% ПДВ
    public decimal Total => Subtotal + Tax;
    public int ItemCount => Items.Sum(i => i.Quantity);
}

// ─── Interface ───────────────────────────────────────────────────────────────

public interface ICartService
{
    CartDto GetCart();
    void AddItem(int serviceId, string serviceName, decimal price, int qty, List<int>? optionIds = null);
    void UpdateQuantity(int serviceId, int qty);
    void RemoveItem(int serviceId);
    void Clear();
}

// ─── Implementation ──────────────────────────────────────────────────────────

public class SessionCartService : ICartService
{
    private const string Key = "cart";
    private readonly IHttpContextAccessor _http;

    public SessionCartService(IHttpContextAccessor http) => _http = http;

    public CartDto GetCart()
    {
        var json = _http.HttpContext?.Session.GetString(Key);
        return json == null ? new CartDto() : JsonSerializer.Deserialize<CartDto>(json) ?? new CartDto();
    }

    public void AddItem(int serviceId, string serviceName, decimal price, int qty, List<int>? optionIds = null)
    {
        var cart = GetCart();
        var existing = cart.Items.FirstOrDefault(i => i.ServiceId == serviceId);
        if (existing != null)
        {
            existing.Quantity += qty;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                ServiceId = serviceId,
                ServiceName = serviceName,
                UnitPrice = price,
                Quantity = qty,
                SelectedOptionIds = optionIds ?? new()
            });
        }
        Save(cart);
    }

    public void UpdateQuantity(int serviceId, int qty)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i => i.ServiceId == serviceId);
        if (item == null) return;
        if (qty <= 0) cart.Items.Remove(item);
        else item.Quantity = qty;
        Save(cart);
    }

    public void RemoveItem(int serviceId)
    {
        var cart = GetCart();
        cart.Items.RemoveAll(i => i.ServiceId == serviceId);
        Save(cart);
    }

    public void Clear()
    {
        _http.HttpContext?.Session.Remove(Key);
    }

    private void Save(CartDto cart)
    {
        var json = JsonSerializer.Serialize(cart);
        _http.HttpContext?.Session.SetString(Key, json);
    }
}
