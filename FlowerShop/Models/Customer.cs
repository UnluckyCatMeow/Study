using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShop.Models;
public class Customer : BaseModel
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    [NotMapped]
    public string FullName => $"{LastName} {FirstName}";
}