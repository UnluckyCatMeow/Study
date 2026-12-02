using FlowerShop.Data;
using FlowerShop.Models;
using FlowerShop.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Services;

public class ReportService(AppDbContext dbContext)
{
    public async Task<ReportsViewModel> BuildAsync(ReportFilter filter)
    {
        filter.DateFrom ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.DateTo ??= DateTime.Today;

        return new ReportsViewModel
        {
            Filter = filter,
            OrderTotals = await GetOrderTotalsAsync(),
            TopProducts = await GetTopProductsAsync(),
            SalesByCategory = await GetSalesByCategoryAsync(),
            DiscountedProducts = await GetDiscountedProductsAsync(),
            LowStock = await GetLowStockAsync(),
            CustomersWithoutOrders = await GetCustomersWithoutOrdersAsync(),
            OrdersInPeriod = await GetOrdersInPeriodAsync(filter.DateFrom.Value, filter.DateTo.Value, filter.ReportStatus),
            RevenueByMonth = await GetRevenueByMonthAsync(),
            ExpensiveProducts = await GetProductsMoreExpensiveThanAsync(filter.MinPrice),
            TopCustomers = await GetTopCustomersAsync()
        };
    }

    public async Task<List<OrderTotalRow>> GetOrderTotalsAsync()
    {
        return await dbContext.Orders
            .Select(o => new OrderTotalRow
            {
                OrderId = o.Id,
                CustomerName = o.Customer.LastName + " " + o.Customer.FirstName,
                Status = o.Status,
                ItemsCount = o.OrderItems.Sum(i => i.Quantity),
                Total = o.OrderItems.Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(r => r.Total)
            .ToListAsync();
    }

    public async Task<List<TopProductRow>> GetTopProductsAsync()
    {
        return await dbContext.OrderItems
            .Where(i => i.Order.Status != OrderStatus.Cancelled)
            .GroupBy(i => i.Product.Name)
            .Select(g => new TopProductRow
            {
                ProductName = g.Key,
                Quantity = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(r => r.Quantity)
            .Take(5)
            .ToListAsync();
    }

    public async Task<List<CategorySalesRow>> GetSalesByCategoryAsync()
    {
        return await dbContext.Categories
            .Select(c => new CategorySalesRow
            {
                CategoryName = c.Name,
                ProductsCount = c.ProductCategories.Count(),
                SoldQuantity = c.ProductCategories
                    .SelectMany(pc => pc.Product.OrderItems)
                    .Where(i => i.Order.Status != OrderStatus.Cancelled)
                    .Sum(i => i.Quantity),
                Revenue = c.ProductCategories
                    .SelectMany(pc => pc.Product.OrderItems)
                    .Where(i => i.Order.Status != OrderStatus.Cancelled)
                    .Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(r => r.Revenue)
            .ToListAsync();
    }

    public async Task<List<DiscountRow>> GetDiscountedProductsAsync()
    {
        return await dbContext.Products
            .Where(p => p.DiscountPercent > 0)
            .Select(p => new DiscountRow
            {
                ProductName = p.Name,
                OldPrice = p.Price,
                DiscountPercent = p.DiscountPercent,
                NewPrice = p.Price * (100 - p.DiscountPercent) / 100
            })
            .OrderByDescending(r => r.DiscountPercent)
            .ToListAsync();
    }

    public async Task<List<Product>> GetLowStockAsync()
    {
        return await dbContext.Products
            .Where(p => p.StockQuantity < 5)
            .OrderBy(p => p.StockQuantity)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Customer>> GetCustomersWithoutOrdersAsync()
    {
        var query =
            from customer in dbContext.Customers
            join order in dbContext.Orders on customer.Id equals order.CustomerId into customerOrders
            from order in customerOrders.DefaultIfEmpty()
            where order == null
            select customer;

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<List<Order>> GetOrdersInPeriodAsync(DateTime dateFrom, DateTime dateTo, OrderStatus? status)
    {
        var until = dateTo.Date.AddDays(1);

        var query = dbContext.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .Where(o => o.CreatedAt >= dateFrom && o.CreatedAt < until);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query.OrderBy(o => o.CreatedAt).AsNoTracking().ToListAsync();
    }

    public async Task<List<MonthRevenueRow>> GetRevenueByMonthAsync()
    {
        return await dbContext.OrderItems
            .Where(i => i.Order.Status != OrderStatus.Cancelled)
            .GroupBy(i => new { i.Order.CreatedAt.Year, i.Order.CreatedAt.Month })
            .Select(g => new MonthRevenueRow
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                OrdersCount = g.Select(i => i.OrderId).Distinct().Count(),
                Revenue = g.Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsMoreExpensiveThanAsync(decimal minPrice)
    {
        return await dbContext.Products
            .FromSql($"SELECT * FROM products WHERE price > {minPrice}")
            .OrderBy(p => p.Price)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<TopCustomerRow>> GetTopCustomersAsync()
    {
        return await dbContext.Customers
            .Select(c => new TopCustomerRow
            {
                CustomerName = c.LastName + " " + c.FirstName,
                Phone = c.Phone,
                OrdersCount = c.Orders.Count(o => o.Status != OrderStatus.Cancelled),
                TotalSpent = c.Orders
                    .Where(o => o.Status != OrderStatus.Cancelled)
                    .SelectMany(o => o.OrderItems)
                    .Sum(i => i.Quantity * i.UnitPrice)
            })
            .Where(r => r.OrdersCount > 0)
            .OrderByDescending(r => r.TotalSpent)
            .Take(5)
            .ToListAsync();
    }
}