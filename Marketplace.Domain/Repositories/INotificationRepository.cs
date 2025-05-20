using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}
