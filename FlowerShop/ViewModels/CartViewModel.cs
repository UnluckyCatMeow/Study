using FlowerShop.Models;

namespace FlowerShop.ViewModels;

public class CartLine
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Sum => Product.FinalPrice * Quantity;
}

public class CartViewModel
{
    public List<CartLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.Sum);
    public CheckoutViewModel Checkout { get; set; } = new();
}