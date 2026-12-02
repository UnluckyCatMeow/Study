using System.ComponentModel.DataAnnotations;

namespace FlowerShop.ViewModels;

public class CustomerFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть прізвище")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть ім'я")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть телефон")]
    [RegularExpression(@"^\+380[0-9]{9}$", ErrorMessage = "Формат телефону: +380XXXXXXXXX")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Некоректна адреса пошти")]
    [StringLength(100)]
    public string? Email { get; set; }
}