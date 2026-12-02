using FlowerShop.Repositories;
using FlowerShop.Services;
using FlowerShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

// Кошик і оформлення замовлення
public class CartController(
    CartService cartService,
    IProductRepository productRepository,
    OrderService orderService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await BuildModelAsync(new CheckoutViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var product = await productRepository.GetByIdAsync(productId);
        if (product != null && quantity > product.StockQuantity)
        {
            quantity = product.StockQuantity;
            TempData["Error"] = $"Букета «{product.Name}» є лише {product.StockQuantity} шт.";
        }

        cartService.Update(productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        cartService.Remove(productId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout([Bind(Prefix = "Checkout")] CheckoutViewModel checkout)
    {
        if (!ModelState.IsValid)
            return View("Index", await BuildModelAsync(checkout));

        try
        {
            var orderId = await orderService.PlaceOrderAsync(checkout, cartService.GetItems());
            cartService.Clear();
            TempData["OrderId"] = orderId;
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
            return View("Index", await BuildModelAsync(checkout));
        }
    }

    private async Task<CartViewModel> BuildModelAsync(CheckoutViewModel checkout)
    {
        var model = new CartViewModel { Checkout = checkout };

        foreach (var item in cartService.GetItems())
        {
            var product = await productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
                model.Lines.Add(new CartLine { Product = product, Quantity = item.Quantity });
        }

        return model;
    }
}