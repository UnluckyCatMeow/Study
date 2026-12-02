using FlowerShop.Models;

namespace FlowerShop.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<List<Product>> GetCatalogAsync(string? search, int? categoryId);
    Task<Product?> GetByIdAsync(int id);
    Task CreateAsync(Product product, List<int> categoryIds);
    Task UpdateAsync(Product product, List<int> categoryIds);
    Task<bool> DeleteAsync(Product product);
    Task<bool> NameExistsAsync(string name, int? exceptId = null);
}