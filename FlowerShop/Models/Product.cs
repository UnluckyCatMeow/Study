using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShop.Models;
public class Product : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int DiscountPercent { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;


    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [NotMapped]
    public decimal FinalPrice => Math.Round(Price * (100 - DiscountPercent) / 100, 2);
}