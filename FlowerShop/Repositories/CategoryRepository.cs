using FlowerShop.Data;
using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class CategoryRepository(AppDbContext dbContext) : ICategoryRepository
{
    public async Task<List<Category>> GetAllAsync()
    {
        return await dbContext.Categories
            .Include(c => c.ProductCategories)
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await dbContext.Categories.FindAsync(id);
    }

    public async Task CreateAsync(Category category)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        dbContext.Categories.Update(category);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> NameExistsAsync(string name, int? exceptId = null)
    {
        return await dbContext.Categories
            .AnyAsync(c => c.Name == name && (exceptId == null || c.Id != exceptId));
    }
}