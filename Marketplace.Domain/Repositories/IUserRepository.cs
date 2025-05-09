using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string Username, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes);
    Task<User?> GetByEmailAsync(string Email, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes);
    Task<User?> GetByEmailOrUsernameAsync(string email, CancellationToken cancellationToken, params Expression<Func<User, object>>[] includes);
}
