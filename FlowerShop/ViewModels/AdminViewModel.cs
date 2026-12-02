using FlowerShop.Models;

namespace FlowerShop.ViewModels;

public class AdminViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public List<string> ProductImages { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();

    public List<Order> Orders { get; set; } = new();
    public OrderStatus? StatusFilter { get; set; }

    public ReportsViewModel Reports { get; set; } = new();

    public List<Order> FilteredOrders =>
        StatusFilter == null
            ? Orders
            : Orders.Where(o => o.Status == StatusFilter).ToList();

    private static DateTime MonthStart => new(DateTime.Today.Year, DateTime.Today.Month, 1);

    public int NewOrdersCount =>
        Orders.Count(o => o.Status == OrderStatus.New);

    public int InProgressCount =>
        Orders.Count(o => o.Status == OrderStatus.InProgress);

    public List<Order> DeliveredThisMonth =>
        Orders.Where(o => o.Status == OrderStatus.Delivered && o.CreatedAt >= MonthStart).ToList();

    public decimal RevenueThisMonth =>
        DeliveredThisMonth.Sum(o => o.Total);

    public List<Product> LowStockProducts =>
        Products.Where(p => p.IsActive && p.StockQuantity < 5)
                .OrderBy(p => p.StockQuantity)
                .ToList();

    public List<Order> UpcomingDeliveries =>
        Orders.Where(o => o.Status == OrderStatus.New || o.Status == OrderStatus.InProgress)
              .OrderBy(o => o.DeliveryDate ?? DateTime.MaxValue)
              .Take(5)
              .ToList();
}