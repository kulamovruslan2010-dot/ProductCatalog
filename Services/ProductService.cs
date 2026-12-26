using Microsoft.EntityFrameworkCore;
using ProductCatalog.DTOs;
using ProductCatalog.Exceptions;
using ProductCatalog.Mappings;
using ProductCatalog.Models;
using ProductCatalog.Repositories;

namespace ProductCatalog.Services;

/// <summary>
/// Реализация бизнес-логики для товаров.
/// </summary>
public class ProductService : IProductService
{
    private readonly IRepository<Product> _products;

    private readonly IRepository<ProductCategory> _categories;

    public ProductService(IRepository<Product> products, IRepository<ProductCategory> categories)
    {
        _products = products;
        _categories = categories;
    }

    public async Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default)
    {
        var products = await _products.GetAllAsync(
            include: query => query.Include(p => p.Category),
            ct: ct);

        return products.Select(p => p.ToDto()).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await _products.FindByIdAsync(
            id,
            include: query => query.Include(p => p.Category),
            ct: ct);

        return product?.ToDto();
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto, CancellationToken ct = default)
    {
        // Товар не может ссылаться на несуществующую категорию
        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        var product = dto.ToEntity();

        await _products.AddAsync(product, ct);
        await _products.SaveChangesAsync(ct);

        // Перечитываем товар вместе с категорией, чтобы вернуть её название в ответе
        var created = await _products.FindByIdAsync(
            product.Id,
            include: query => query.Include(p => p.Category),
            ct: ct);

        return created!.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductUpdateDto dto, CancellationToken ct = default)
    {
        var product = await _products.FindByIdAsync(id, ct: ct)
            ?? throw new NotFoundException($"Товар с идентификатором {id} не найден.");

        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        product.Name = dto.Name.Trim();
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;

        _products.Update(product);
        await _products.SaveChangesAsync(ct);

        // Перечитываем с новой категорией, чтобы в ответе было актуальное её название
        var updated = await _products.FindByIdAsync(
            id,
            include: query => query.Include(p => p.Category),
            ct: ct);

        return updated!.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _products.FindByIdAsync(id, ct: ct);

        if (product is null)
        {
            return false;
        }

        _products.Remove(product);
        await _products.SaveChangesAsync(ct);

        return true;
    }

    /// <summary>Бросает NotFoundException, если категории с таким Id нет.</summary>
    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await _categories.ExistsAsync(c => c.Id == categoryId, ct))
        {
            throw new NotFoundException($"Категория с идентификатором {categoryId} не найдена.");
        }
    }
}
