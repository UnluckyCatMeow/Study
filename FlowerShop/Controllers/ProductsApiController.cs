using System.ComponentModel.DataAnnotations;
using FlowerShop.Models;
using FlowerShop.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

public record ProductDto(
    int Id,
    [Required, StringLength(100)] string Name,
    [StringLength(1000)] string? Description,
    [Range(0.01, 1000000)] decimal Price,
    [Range(0, 100000)] int StockQuantity,
    [Range(0, 90)] int DiscountPercent,
    bool IsActive,
    List<int> CategoryIds);

[Authorize]
[ApiController]
[Route("api/products")]
public class ProductsApiController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll()
    {
        var products = await productRepository.GetAllAsync();
        return products.Select(ToDto).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        return ToDto(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductDto dto)
    {
        if (!await CategoriesExistAsync(dto.CategoryIds))
            return BadRequest("Вказано категорію, якої не існує.");

        if (await productRepository.NameExistsAsync(dto.Name.Trim()))
            return Conflict($"Товар «{dto.Name}» уже існує.");

        var product = new Product();
        Fill(product, dto);
        await productRepository.CreateAsync(product, dto.CategoryIds);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(product));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductDto dto)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        if (!await CategoriesExistAsync(dto.CategoryIds))
            return BadRequest("Вказано категорію, якої не існує.");

        if (await productRepository.NameExistsAsync(dto.Name.Trim(), id))
            return Conflict($"Товар «{dto.Name}» уже існує.");

        Fill(product, dto);
        await productRepository.UpdateAsync(product, dto.CategoryIds);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        if (!await productRepository.DeleteAsync(product))
            return Conflict("Цей товар уже купували, тому його не можна видалити.");

        return NoContent();
    }

    private async Task<bool> CategoriesExistAsync(List<int> ids)
    {
        var known = (await categoryRepository.GetAllAsync()).Select(c => c.Id);
        return !ids.Except(known).Any();
    }

    private static void Fill(Product product, ProductDto dto)
    {
        product.Name = dto.Name.Trim();
        product.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.DiscountPercent = dto.DiscountPercent;
        product.IsActive = dto.IsActive;
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.DiscountPercent, p.IsActive,
        p.ProductCategories.Select(pc => pc.CategoryId).ToList());
}