using System.ComponentModel.DataAnnotations;

namespace FlowerShop.ViewModels;
public class LoginViewModel
{
    [Required(ErrorMessage = "Вкажіть логін")]
    [Display(Name = "Логін")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть пароль")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}