using FlowerShop.Models;

namespace FlowerShop.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync(OrderStatus? status = null);
    Task<Order?> GetByIdAsync(int id);
    Task<Order?> FindForCustomerAsync(int id, string phone);
}