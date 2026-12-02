namespace FlowerShop.Models;

public class User : BaseModel
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}