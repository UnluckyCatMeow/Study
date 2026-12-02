using FlowerShop.Data;
using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    public async Task<List<Product>> GetAllAsync()
    {
        return await dbContext.Products
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .OrderBy(p => p.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Product>> GetCatalogAsync(string? search, int? categoryId)
    {
        var query = dbContext.Products.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{search}%"));

        if (categoryId.HasValue)
            query = query.Where(p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId));

        return await query.OrderBy(p => p.Name).AsNoTracking().ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await dbContext.Products
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task CreateAsync(Product product, List<int> categoryIds)
    {
        foreach (var categoryId in categoryIds)
            product.ProductCategories.Add(new ProductCategory { CategoryId = categoryId });

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product, List<int> categoryIds)
    {
        var toRemove = product.ProductCategories
            .Where(pc => !categoryIds.Contains(pc.CategoryId))
            .ToList();
        foreach (var link in toRemove)
            product.ProductCategories.Remove(link);

        var existing = product.ProductCategories.Select(pc => pc.CategoryId).ToList();
        foreach (var categoryId in categoryIds.Except(existing))
            product.ProductCategories.Add(new ProductCategory { CategoryId = categoryId });

        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Product product)
    {
        bool wasOrdered = await dbContext.OrderItems.AnyAsync(oi => oi.ProductId == product.Id);
        if (wasOrdered)
            return false;

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NameExistsAsync(string name, int? exceptId = null)
    {
        return await dbContext.Products
            .AnyAsync(p => p.Name == name && (exceptId == null || p.Id != exceptId));
    }
}