using System.Diagnostics;
using FlowerShop.Models;
using FlowerShop.Repositories;
using FlowerShop.Services;
using FlowerShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

public class HomeController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IOrderRepository orderRepository,
    CartService cartService) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, int? checkId, string? checkPhone)
    {
        var model = new CatalogViewModel
        {
            Products = await productRepository.GetCatalogAsync(search, categoryId),
            Categories = await categoryRepository.GetAllAsync(),
            Search = search,
            CategoryId = categoryId,
            CheckId = checkId,
            CheckPhone = checkPhone
        };

        if (checkId.HasValue && !string.IsNullOrWhiteSpace(checkPhone))
            model.CheckedOrder = await orderRepository.FindForCustomerAsync(checkId.Value, checkPhone.Trim());

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, string? returnUrl)
    {
        var product = await productRepository.GetByIdAsync(productId);

        if (product == null || !product.IsActive || product.StockQuantity == 0)
        {
            TempData["Error"] = "Цього букета зараз немає в наявності.";
        }
        else
        {
            var inCart = cartService.GetItems().FirstOrDefault(i => i.ProductId == productId)?.Quantity ?? 0;

            if (inCart + 1 > product.StockQuantity)
            {
                TempData["Error"] = $"У кошику вже всі {product.StockQuantity} шт. «{product.Name}».";
            }
            else
            {
                cartService.Add(productId);
                TempData["Success"] = $"«{product.Name}» додано в кошик";
            }
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}