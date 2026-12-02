using FlowerShop.Models;

namespace FlowerShop.Repositories;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer?> GetByPhoneAsync(string phone);
    Task CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(Customer customer);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId = null);
}