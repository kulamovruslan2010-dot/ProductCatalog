using ProductCatalog.DTOs;
using ProductCatalog.Models;

namespace ProductCatalog.Mappings;

/// <summary>
/// Ручное отображение сущностей в DTO и обратно. Для небольших проектов это
/// проще и прозрачнее, чем AutoMapper; в большом проекте можно подключить AutoMapper.
/// </summary>
public static class MappingExtensions
{
    public static CategoryDto ToDto(this ProductCategory category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description
    };

    public static ProductCategory ToEntity(this CategoryCreateDto dto) => new()
    {
        Name = dto.Name.Trim(),
        Description = dto.Description?.Trim()
    };

    public static ProductDto ToDto(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name
    };

    public static Product ToEntity(this ProductCreateDto dto) => new()
    {
        Name = dto.Name.Trim(),
        Description = dto.Description?.Trim(),
        Price = dto.Price,
        CategoryId = dto.CategoryId
    };
}
