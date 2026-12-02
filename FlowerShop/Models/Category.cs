namespace FlowerShop.Models;

public class Category : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}