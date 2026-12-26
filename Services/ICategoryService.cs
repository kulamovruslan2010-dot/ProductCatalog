using ProductCatalog.DTOs;

namespace ProductCatalog.Services;

/// <summary>
/// Операции с категориями на уровне бизнес-логики.
/// </summary>
public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default);

    /// <returns>DTO категории или null, если категория не найдена.</returns>
    Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<CategoryDto> CreateAsync(CategoryCreateDto dto, CancellationToken ct = default);

    /// <exception cref="Exceptions.NotFoundException">Категория не найдена.</exception>
    Task<CategoryDto> UpdateAsync(int id, CategoryUpdateDto dto, CancellationToken ct = default);

    /// <returns>true — удалена; false — не найдена.</returns>
    /// <exception cref="Exceptions.ConflictException">В категории есть товары.</exception>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
