using ProductCatalog.DTOs;

namespace ProductCatalog.Services;

/// <summary>
/// Операции с товарами на уровне бизнес-логики.
/// </summary>
public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default);

    /// <returns>DTO товара или null, если товар не найден.</returns>
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <exception cref="Exceptions.NotFoundException">Указанная категория не существует.</exception>
    Task<ProductDto> CreateAsync(ProductCreateDto dto, CancellationToken ct = default);

    /// <exception cref="Exceptions.NotFoundException">Товар или категория не найдены.</exception>
    Task<ProductDto> UpdateAsync(int id, ProductUpdateDto dto, CancellationToken ct = default);

    /// <returns>true — удалён; false — не найден.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
