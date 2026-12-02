using System.ComponentModel.DataAnnotations;

namespace FlowerShop.ViewModels;

public class CategoryFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }
}