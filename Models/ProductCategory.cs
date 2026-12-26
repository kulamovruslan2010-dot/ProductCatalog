namespace ProductCatalog.Models;

/// <summary>
/// Категория товара.
/// </summary>
public class ProductCategory
{
    /// <summary>Уникальный идентификатор категории.</summary>
    public int Id { get; set; }

    /// <summary>Название категории.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание категории (необязательно).</summary>
    public string? Description { get; set; }

    /// <summary>Товары, относящиеся к категории.</summary>
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
