using ProductCatalog.DTOs;
using ProductCatalog.Exceptions;
using ProductCatalog.Mappings;
using ProductCatalog.Models;
using ProductCatalog.Repositories;

namespace ProductCatalog.Services;

/// <summary>
/// Реализация бизнес-логики для категорий.
/// Не знает деталей HTTP и хранения данных — этим занимаются контроллер и репозиторий.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IRepository<ProductCategory> _categories;

    // Нужен, чтобы проверить, что категорию не удаляют вместе с товарами
    private readonly IRepository<Product> _products;

    public CategoryService(IRepository<ProductCategory> categories, IRepository<Product> products)
    {
        _categories = categories;
        _products = products;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var categories = await _categories.GetAllAsync(ct: ct);
        return categories.Select(c => c.ToDto()).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var category = await _categories.FindByIdAsync(id, ct: ct);
        return category?.ToDto();
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateDto dto, CancellationToken ct = default)
    {
        var category = dto.ToEntity();

        await _categories.AddAsync(category, ct);
        await _categories.SaveChangesAsync(ct);

        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryUpdateDto dto, CancellationToken ct = default)
    {
        var category = await _categories.FindByIdAsync(id, ct: ct)
            ?? throw new NotFoundException($"Категория с идентификатором {id} не найдена.");

        category.Name = dto.Name.Trim();
        category.Description = dto.Description?.Trim();

        _categories.Update(category);
        await _categories.SaveChangesAsync(ct);

        return category.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await _categories.FindByIdAsync(id, ct: ct);

        if (category is null)
        {
            return false;
        }

        // Нельзя удалять категорию, на которую ссылаются товары (в БД это ограничение Restrict)
        var productsInCategory = await _products.CountAsync(p => p.CategoryId == id, ct);
        if (productsInCategory > 0)
        {
            throw new ConflictException(
                "Нельзя удалить категорию, в которой есть товары. Сначала удалите товары или переместите их в другую категорию.");
        }

        _categories.Remove(category);
        await _categories.SaveChangesAsync(ct);

        return true;
    }
}
