using FlowerShop.Data;
using FlowerShop.Models;
using FlowerShop.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Services;

public class OrderService(AppDbContext dbContext)
{
    public async Task<int> PlaceOrderAsync(CheckoutViewModel data, List<CartItem> cart)
    {
        if (cart.Count == 0)
            throw new InvalidOperationException("Кошик порожній.");

        if (data.DeliveryDate!.Value.Date < DateTime.Today)
            throw new InvalidOperationException("Дата доставки не може бути в минулому.");

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        var customer = await dbContext.Customers.FirstOrDefaultAsync(c => c.Phone == data.Phone);
        if (customer == null)
        {
            var email = string.IsNullOrWhiteSpace(data.Email) ? null : data.Email.Trim().ToLowerInvariant();

            if (email != null && await dbContext.Customers.AnyAsync(c => c.Email == email))
                throw new InvalidOperationException(
                    "Ця пошта вже прив'язана до іншого номера телефону. Вкажіть інший email або залиште поле порожнім.");

            customer = new Customer
            {
                LastName = data.LastName.Trim(),
                FirstName = data.FirstName.Trim(),
                Phone = data.Phone,
                Email = email
            };
            dbContext.Customers.Add(customer);
        }

        var order = new Order
        {
            Customer = customer,
            DeliveryDate = data.DeliveryDate,
            DeliveryAddress = string.IsNullOrWhiteSpace(data.DeliveryAddress) ? null : data.DeliveryAddress.Trim(),
            CardText = string.IsNullOrWhiteSpace(data.CardText) ? null : data.CardText.Trim(),
            Status = OrderStatus.New
        };

        foreach (var item in cart)
        {
            var product = await dbContext.Products.FindAsync(item.ProductId);

            if (product == null || !product.IsActive)
                throw new InvalidOperationException("Один із товарів більше не продається.");

            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException(
                    $"Букета «{product.Name}» залишилось лише {product.StockQuantity} шт.");

            product.StockQuantity -= item.Quantity;

            order.OrderItems.Add(new OrderItem
            {
                Product = product,
                Quantity = item.Quantity,
                UnitPrice = product.FinalPrice
            });
        }

        dbContext.Orders.Add(order);
        await SaveAsync();
        await transaction.CommitAsync();

        return order.Id;
    }

    public async Task ChangeStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await dbContext.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new InvalidOperationException("Замовлення не знайдено.");

        if (order.Status == newStatus)
            return;

        if (order.Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Виконане замовлення змінити не можна.");

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
                item.Product.StockQuantity += item.Quantity;
        }
        else if (order.Status == OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
            {
                if (item.Product.StockQuantity < item.Quantity)
                    throw new InvalidOperationException(
                        $"Не вистачає «{item.Product.Name}» на складі, щоб відновити замовлення.");

                item.Product.StockQuantity -= item.Quantity;
            }
        }

        order.Status = newStatus;
        await SaveAsync();
        await transaction.CommitAsync();
    }

    public async Task DeleteAsync(int orderId)
    {
        var order = await dbContext.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new InvalidOperationException("Замовлення не знайдено.");

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        if (order.Status == OrderStatus.New || order.Status == OrderStatus.InProgress)
        {
            foreach (var item in order.OrderItems)
                item.Product.StockQuantity += item.Quantity;
        }

        dbContext.Orders.Remove(order);
        await SaveAsync();
        await transaction.CommitAsync();
    }

    private async Task SaveAsync()
    {
        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException(
                "Дані щойно змінив хтось інший (наприклад, залишок товару). Спробуйте ще раз.");
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException(
                "Не вдалося зберегти: такий телефон або email уже використовується.");
        }
    }
}