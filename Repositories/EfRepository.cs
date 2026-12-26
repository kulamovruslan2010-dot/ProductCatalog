using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;

namespace ProductCatalog.Repositories;

/// <summary>
/// Реализация репозитория поверх EF Core.
/// Все сущности проекта имеют целочисленный первичный ключ Id — на это опирается FindByIdAsync.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _set;

    public EfRepository(AppDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public async Task<List<T>> GetAllAsync(
        Func<IQueryable<T>, IQueryable<T>>? include = null,
        CancellationToken ct = default)
    {
        IQueryable<T> query = _set.AsNoTracking();

        if (include is not null)
        {
            query = include(query);
        }

        return await query.ToListAsync(ct);
    }

    public async Task<T?> FindByIdAsync(
        int id,
        Func<IQueryable<T>, IQueryable<T>>? include = null,
        CancellationToken ct = default)
    {
        IQueryable<T> query = _set;

        if (include is not null)
        {
            query = include(query);
        }

        // Без AsNoTracking: найденную сущность можно сразу изменять и сохранять
        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, ct);
    }

    public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        _set.AsNoTracking().AnyAsync(predicate, ct);

    public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        IQueryable<T> query = _set.AsNoTracking();
        return (predicate is null ? query : query.Where(predicate)).CountAsync(ct);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await _set.AddAsync(entity, ct);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
