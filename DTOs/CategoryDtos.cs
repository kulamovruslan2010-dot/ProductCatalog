using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.DTOs;

/// <summary>Тело запроса на создание категории.</summary>
public class CategoryCreateDto
{
    [Required(ErrorMessage = "Название категории обязательно")]
    [MaxLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
    public string? Description { get; set; }
}

/// <summary>Тело запроса на обновление категории.</summary>
public class CategoryUpdateDto
{
    [Required(ErrorMessage = "Название категории обязательно")]
    [MaxLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
    public string? Description { get; set; }
}

/// <summary>Категория в ответах API.</summary>
public class CategoryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
