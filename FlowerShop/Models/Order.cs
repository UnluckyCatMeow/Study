using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerShop.Models;

public class Order : BaseModel
{
    public int CustomerId { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? CardText { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.New;

    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [NotMapped]
    public decimal Total => OrderItems.Sum(i => i.Quantity * i.UnitPrice);
}