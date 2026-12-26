using System.Linq.Expressions;

namespace ProductCatalog.Repositories;

/// <summary>
/// Универсальный репозиторий (паттерн Repository). Абстрагирует работу с хранилищем
/// для любой сущности: сервисы не зависят от EF Core напрямую, что упрощает
/// тестирование и замену хранилища (принципы SOLID: DIP, ISP).
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>Возвращает все сущности (без отслеживания изменений).</summary>
    /// <param name="include">Необязательная проекция для жадной загрузки связанных данных.</param>
    Task<List<T>> GetAllAsync(
        Func<IQueryable<T>, IQueryable<T>>? include = null,
        CancellationToken ct = default);

    /// <summary>Находит сущность по целочисленному идентификатору.</summary>
    Task<T?> FindByIdAsync(
        int id,
        Func<IQueryable<T>, IQueryable<T>>? include = null,
        CancellationToken ct = default);

    /// <summary>Проверяет наличие сущности по условию.</summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    /// <summary>Считает количество сущностей (по условию, если оно задано).</summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);

    /// <summary>Добавляет новую сущность (без сохранения — см. SaveChangesAsync).</summary>
    Task AddAsync(T entity, CancellationToken ct = default);

    /// <summary>Помечает сущность как изменённую (без сохранения).</summary>
    void Update(T entity);

    /// <summary>Помечает сущность на удаление (без сохранения).</summary>
    void Remove(T entity);

    /// <summary>Сохраняет накопленные изменения (роль Unit of Work в рамках контекста).</summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
