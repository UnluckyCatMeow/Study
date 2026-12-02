using System.ComponentModel.DataAnnotations;

namespace FlowerShop.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Вкажіть прізвище")]
    [StringLength(50)]
    [Display(Name = "Прізвище")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть ім'я")]
    [StringLength(50)]
    [Display(Name = "Ім'я")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть телефон")]
    [RegularExpression(@"^\+380[0-9]{9}$", ErrorMessage = "Формат телефону: +380XXXXXXXXX")]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Некоректна адреса пошти")]
    [StringLength(100)]
    [Display(Name = "Email (необов'язково)")]
    public string? Email { get; set; }

    [StringLength(255)]
    [Display(Name = "Адреса доставки (порожньо — самовивіз)")]
    public string? DeliveryAddress { get; set; }

    [Required(ErrorMessage = "Вкажіть дату і час")]
    [Display(Name = "Дата і час доставки")]
    public DateTime? DeliveryDate { get; set; }

    [StringLength(255)]
    [Display(Name = "Текст листівки")]
    public string? CardText { get; set; }
}