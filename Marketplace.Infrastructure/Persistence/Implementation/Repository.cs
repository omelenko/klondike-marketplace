using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Marketplace.Infrastructure.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly DbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken, params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id, cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        string? orderBy = null,
        bool descending = false,
        int? page = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        if (!string.IsNullOrEmpty(orderBy))
        {
            query = descending
                ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                : query.OrderBy(e => EF.Property<object>(e, orderBy));
        }

        if (page.HasValue && pageSize.HasValue)
        {
            query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public virtual async Task<PagedResult<TEntity>> GetPagedAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        string? orderBy = null,
        bool descending = false,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _dbSet;

        // Застосовуємо фільтр
        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Включаємо пов'язані сутності
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Отримуємо загальну кількість записів (ефективний запит COUNT на рівні БД)
        int totalCount = await query.CountAsync(cancellationToken);

        // Застосовуємо сортування
        if (!string.IsNullOrEmpty(orderBy))
        {
            // Normalize property name to handle case sensitivity
            var normalizedOrderBy = NormalizePropertyName(orderBy);

            query = descending
                ? query.OrderByDescending(e => EF.Property<object>(e, normalizedOrderBy))
                : query.OrderBy(e => EF.Property<object>(e, normalizedOrderBy));
        }

        // Застосовуємо пагінацію
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // Повертаємо результат з пагінацією
        return new PagedResult<TEntity>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public virtual async Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbSet.AnyAsync(e => EF.Property<Guid>(e, "Id") == id, cancellationToken);
    }

    /// <summary>
    /// Normalizes property names to handle case sensitivity issues
    /// Maps common lowercase property names to their correct PascalCase equivalents
    /// </summary>
    /// <param name="propertyName">The property name to normalize</param>
    /// <returns>The normalized property name</returns>
    private string NormalizePropertyName(string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return propertyName;

        // Handle common timestamp properties
        return propertyName.ToLowerInvariant() switch
        {
            "createdat" => "CreatedAt",
            "updatedat" => "UpdatedAt",
            "id" => "Id",
            "name" => "Name",
            "email" => "Email",
            "username" => "Username",
            "status" => "Status",
            "approvedat" => "ApprovedAt",
            _ => propertyName // Return original if no mapping found
        };
    }
}