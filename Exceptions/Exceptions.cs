namespace ProductCatalog.Exceptions;

/// <summary>
/// Сущность не найдена. Обрабатывается глобально и маппится на HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

/// <summary>
/// Конфликт данных (например, попытка удалить используемую категорию). Маппится на HTTP 409.
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
