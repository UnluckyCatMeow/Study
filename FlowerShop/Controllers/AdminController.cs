using FlowerShop.Models;
using FlowerShop.Repositories;
using FlowerShop.Services;
using FlowerShop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Controllers;

[Authorize]
public class AdminController(
    ICategoryRepository categoryRepository,
    IProductRepository productRepository,
    ICustomerRepository customerRepository,
    IOrderRepository orderRepository,
    OrderService orderService,
    ReportService reportService,
    IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index(OrderStatus? status, ReportFilter report)
    {
        var model = new AdminViewModel
        {
            Categories = await categoryRepository.GetAllAsync(),
            Products = await productRepository.GetAllAsync(),
            ProductImages = GetProductImages(),
            Customers = await customerRepository.GetAllAsync(),
            Orders = await orderRepository.GetAllAsync(),
            StatusFilter = status,
            Reports = await reportService.BuildAsync(report)
        };
        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeOrderStatus(int id, OrderStatus status)
    {
        try
        {
            await orderService.ChangeStatusAsync(id, status);
            TempData["Success"] = $"Замовлення №{id}: статус «{status.ToUkrainian()}».";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return BackTo("orders");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        try
        {
            await orderService.DeleteAsync(id);
            TempData["Success"] = $"Замовлення №{id} видалено.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return BackTo("orders");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProduct(ProductFormModel form)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Перевірте, чи правильно заповнені поля товару.";
            return BackTo("products");
        }

        var name = form.Name.Trim();
        if (await productRepository.NameExistsAsync(name, form.Id == 0 ? null : form.Id))
        {
            TempData["Error"] = $"Товар «{name}» уже існує.";
            return BackTo("products");
        }

        if (form.Id == 0)
        {
            var product = new Product();
            FillProduct(product, form);
            await productRepository.CreateAsync(product, form.CategoryIds);
            TempData["Success"] = "Товар додано.";
        }
        else
        {
            var product = await productRepository.GetByIdAsync(form.Id);
            if (product == null)
                return NotFound();

            FillProduct(product, form);
            await productRepository.UpdateAsync(product, form.CategoryIds);
            TempData["Success"] = "Зміни збережено.";
        }

        return BackTo("products");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleProduct(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        product.IsActive = !product.IsActive;
        var categoryIds = product.ProductCategories.Select(pc => pc.CategoryId).ToList();
        await productRepository.UpdateAsync(product, categoryIds);

        TempData["Success"] = product.IsActive
            ? $"«{product.Name}» знову в каталозі."
            : $"«{product.Name}» приховано з каталогу.";
        return BackTo("products");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        if (await productRepository.DeleteAsync(product))
            TempData["Success"] = "Товар видалено.";
        else
            TempData["Error"] = $"«{product.Name}» уже купували, тому його не можна видалити. Його можна приховати кнопкою з оком.";

        return BackTo("products");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(CategoryFormModel form)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Перевірте, чи правильно заповнені поля.";
            return BackTo("categories");
        }

        var name = form.Name.Trim();
        if (await categoryRepository.NameExistsAsync(name, form.Id == 0 ? null : form.Id))
        {
            TempData["Error"] = $"Категорія «{name}» уже існує.";
            return BackTo("categories");
        }

        if (form.Id == 0)
        {
            await categoryRepository.CreateAsync(new Category
            {
                Name = name,
                Description = Clean(form.Description)
            });
            TempData["Success"] = "Категорію додано.";
        }
        else
        {
            var category = await categoryRepository.GetByIdAsync(form.Id);
            if (category == null)
                return NotFound();

            category.Name = name;
            category.Description = Clean(form.Description);
            await categoryRepository.UpdateAsync(category);
            TempData["Success"] = "Зміни збережено.";
        }

        return BackTo("categories");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category != null)
        {
            await categoryRepository.DeleteAsync(category);
            TempData["Success"] = "Категорію видалено.";
        }
        return BackTo("categories");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCustomer(CustomerFormModel form)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Перевірте поля клієнта. Телефон — у форматі +380XXXXXXXXX.";
            return BackTo("customers");
        }

        if (await customerRepository.PhoneExistsAsync(form.Phone, form.Id == 0 ? null : form.Id))
        {
            TempData["Error"] = $"Клієнт з телефоном {form.Phone} уже є.";
            return BackTo("customers");
        }

        try
        {
            if (form.Id == 0)
            {
                var customer = new Customer();
                FillCustomer(customer, form);
                await customerRepository.CreateAsync(customer);
                TempData["Success"] = "Клієнта додано.";
            }
            else
            {
                var customer = await customerRepository.GetByIdAsync(form.Id);
                if (customer == null)
                    return NotFound();

                FillCustomer(customer, form);
                await customerRepository.UpdateAsync(customer);
                TempData["Success"] = "Зміни збережено.";
            }
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Така пошта вже використовується іншим клієнтом.";
        }

        return BackTo("customers");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await customerRepository.GetByIdAsync(id);
        if (customer == null)
            return NotFound();

        if (await customerRepository.DeleteAsync(customer))
            TempData["Success"] = "Клієнта видалено.";
        else
            TempData["Error"] = $"У клієнта {customer.FullName} є замовлення, тому його не можна видалити.";

        return BackTo("customers");
    }


    // Повертає на сторінку адмінки одразу до потрібного блоку (/Admin#products)
    private IActionResult BackTo(string section)
    {
        return RedirectToAction(nameof(Index), null, null, section);
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static void FillProduct(Product product, ProductFormModel form)
    {
        product.Name = form.Name.Trim();
        product.Description = Clean(form.Description);
        product.Price = form.Price;
        product.StockQuantity = form.StockQuantity;
        product.DiscountPercent = form.DiscountPercent;
        product.ImageUrl = Clean(form.ImageUrl);
        product.IsActive = form.IsActive;
    }

    private static void FillCustomer(Customer customer, CustomerFormModel form)
    {
        customer.LastName = form.LastName.Trim();
        customer.FirstName = form.FirstName.Trim();
        customer.Phone = form.Phone.Trim();
        customer.Email = Clean(form.Email)?.ToLowerInvariant();
    }

    private List<string> GetProductImages()
    {
        var folder = Path.Combine(environment.WebRootPath, "images", "products");
        if (!Directory.Exists(folder))
            return new List<string>();

        return Directory.GetFiles(folder)
            .Select(file => "/images/products/" + Path.GetFileName(file))
            .OrderBy(path => path)
            .ToList();
    }
}