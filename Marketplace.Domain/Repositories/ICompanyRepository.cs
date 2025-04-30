using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface ICompanyRepository : IRepository<Company>
{
    Task<Company?> GetBySlugAsync(string Slug, CancellationToken cancellationToken, params Expression<Func<Company, object>>[] includes);
}
