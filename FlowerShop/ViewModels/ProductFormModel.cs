using System.ComponentModel.DataAnnotations;

namespace FlowerShop.ViewModels;

public class ProductFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Ціна має бути більшою за 0")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Кількість не може бути від'ємною")]
    public int StockQuantity { get; set; }

    [Range(0, 90, ErrorMessage = "Знижка — від 0 до 90 %")]
    public int DiscountPercent { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }

    public List<int> CategoryIds { get; set; } = new();
}