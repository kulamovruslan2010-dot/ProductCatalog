using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.DTOs;

/// <summary>Тело запроса на создание товара.</summary>
public class ProductCreateDto
{
    [Required(ErrorMessage = "Название товара обязательно")]
    [MaxLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Описание не должно превышать 2000 символов")]
    public string? Description { get; set; }

    [Range(0, 999999999, ErrorMessage = "Цена должна быть неотрицательной и не превышать 999 999 999")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId должен быть положительным числом")]
    public int CategoryId { get; set; }
}

/// <summary>Тело запроса на обновление товара.</summary>
public class ProductUpdateDto
{
    [Required(ErrorMessage = "Название товара обязательно")]
    [MaxLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Описание не должно превышать 2000 символов")]
    public string? Description { get; set; }

    [Range(0, 999999999, ErrorMessage = "Цена должна быть неотрицательной и не превышать 999 999 999")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId должен быть положительным числом")]
    public int CategoryId { get; set; }
}

/// <summary>Товар в ответах API.</summary>
public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    /// <summary>Название категории — удобно для отображения на клиенте.</summary>
    public string? CategoryName { get; set; }
}
