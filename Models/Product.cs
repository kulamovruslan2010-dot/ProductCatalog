namespace ProductCatalog.Models;

/// <summary>
/// Товар.
/// </summary>
public class Product
{
    /// <summary>Уникальный идентификатор товара.</summary>
    public int Id { get; set; }

    /// <summary>Название товара.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание товара (необязательно).</summary>
    public string? Description { get; set; }

    /// <summary>Цена товара.</summary>
    public decimal Price { get; set; }

    /// <summary>Идентификатор категории, к которой относится товар.</summary>
    public int CategoryId { get; set; }

    /// <summary>Навигационное свойство: категория товара.</summary>
    public ProductCategory? Category { get; set; }
}
