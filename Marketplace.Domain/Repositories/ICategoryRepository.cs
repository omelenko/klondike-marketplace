using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string Slug, CancellationToken cancellationToken, params Expression<Func<Category, object>>[] includes);
}
