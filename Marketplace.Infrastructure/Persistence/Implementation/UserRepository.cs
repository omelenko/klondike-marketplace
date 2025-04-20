using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    private readonly DbSet<User> _dbSet;
    public UserRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<User>();
    }

    public async Task<User?> GetByUsernameAsync(string Username, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes)
    {
        IQueryable<User> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(e => EF.Property<string>(e, "Username") == Username, cancellationToken);
    }
    public async Task<User?> GetByEmailAsync(string Email, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes)
    {
        IQueryable<User> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(e => EF.Property<Email>(e, "Email") == Email, cancellationToken);
    }
}