using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface ISellerRequestRepository : IRepository<SellerRequest>
{
    Task ApproveAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task RejectAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task RejectAsync(Guid id, Guid userId, string? reason, CancellationToken cancellationToken);
}
