using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<List<Guid>> GetOrderIdsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
