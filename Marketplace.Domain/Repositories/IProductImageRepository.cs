using Marketplace.Domain.Entities;
using System.Linq.Expressions;

namespace Marketplace.Domain.Repositories;

public interface IProductImageRepository : IRepository<ProductImage>
{
    Task<List<ProductImage>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken, params Expression<Func<ProductImage, object>>[] includes);
}
