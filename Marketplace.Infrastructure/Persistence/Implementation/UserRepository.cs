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

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes)
    {
        IQueryable<User> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(e => e.Username == username, cancellationToken);
    }
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes)
    {
        IQueryable<User> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Load users and filter in memory because of the Email value object
        var users = await query.ToListAsync(cancellationToken);
        return users.FirstOrDefault(u => u.Email.Value == email);
    }

    public async Task<User?> GetByEmailOrUsernameAsync(string emailOrUsername, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes)
    {
        IQueryable<User> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // First try to find by username
        var user = await query
            .Where(u => u.Username == emailOrUsername)
            .FirstOrDefaultAsync(cancellationToken);

        if (user != null)
            return user;

        // If not found by username, try to find by email
        // We need to load users and filter in memory because of the Email value object
        var users = await query.ToListAsync(cancellationToken);
        return users.FirstOrDefault(u => u.Email.Value == emailOrUsername);
    }
}