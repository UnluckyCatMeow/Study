using FlowerShop.Data;
using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public async Task<List<Customer>> GetAllAsync()
    {
        return await dbContext.Customers
            .Include(c => c.Orders)
            .OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await dbContext.Customers.FindAsync(id);
    }

    public async Task<Customer?> GetByPhoneAsync(string phone)
    {
        return await dbContext.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
    }

    public async Task CreateAsync(Customer customer)
    {
        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer customer)
    {
        dbContext.Customers.Update(customer);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Customer customer)
    {
        bool hasOrders = await dbContext.Orders.AnyAsync(o => o.CustomerId == customer.Id);
        if (hasOrders)
            return false;

        dbContext.Customers.Remove(customer);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PhoneExistsAsync(string phone, int? exceptId = null)
    {
        return await dbContext.Customers
            .AnyAsync(c => c.Phone == phone && (exceptId == null || c.Id != exceptId));
    }
}