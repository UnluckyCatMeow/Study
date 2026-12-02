using FlowerShop.Models;

namespace FlowerShop.ViewModels;

public class ReportFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public OrderStatus? ReportStatus { get; set; }
    public decimal MinPrice { get; set; } = 1000;
}

public class OrderTotalRow
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public int ItemsCount { get; set; }
    public decimal Total { get; set; }
}

public class TopProductRow
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Revenue { get; set; }
}

public class DiscountRow
{
    public string ProductName { get; set; } = string.Empty;
    public decimal OldPrice { get; set; }
    public int DiscountPercent { get; set; }
    public decimal NewPrice { get; set; }
}

public class MonthRevenueRow
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int OrdersCount { get; set; }
    public decimal Revenue { get; set; }
}

public class CategorySalesRow
{
    public string CategoryName { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public int SoldQuantity { get; set; }
    public decimal Revenue { get; set; }
}

public class TopCustomerRow
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public decimal TotalSpent { get; set; }
}

public class ReportsViewModel
{
    public ReportFilter Filter { get; set; } = new();

    public List<OrderTotalRow> OrderTotals { get; set; } = new();
    public List<TopProductRow> TopProducts { get; set; } = new();
    public List<CategorySalesRow> SalesByCategory { get; set; } = new();
    public List<DiscountRow> DiscountedProducts { get; set; } = new();
    public List<Product> LowStock { get; set; } = new();
    public List<Customer> CustomersWithoutOrders { get; set; } = new();
    public List<Order> OrdersInPeriod { get; set; } = new();
    public List<MonthRevenueRow> RevenueByMonth { get; set; } = new();
    public List<Product> ExpensiveProducts { get; set; } = new();
    public List<TopCustomerRow> TopCustomers { get; set; } = new();
}