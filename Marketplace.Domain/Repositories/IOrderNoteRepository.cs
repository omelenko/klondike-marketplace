using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IOrderNoteRepository : IRepository<OrderNote>
{
    Task<List<OrderNote>> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
}
