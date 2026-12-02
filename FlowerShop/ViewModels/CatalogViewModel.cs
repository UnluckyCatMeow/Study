using FlowerShop.Models;

namespace FlowerShop.ViewModels;

public class CatalogViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? CheckId { get; set; }
    public string? CheckPhone { get; set; }
    public Order? CheckedOrder { get; set; }
}