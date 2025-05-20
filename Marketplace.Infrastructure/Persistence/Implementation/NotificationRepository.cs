using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    private readonly DbSet<Notification> _dbSet;
    private readonly DbContext _context;

    public NotificationRepository(MarketplaceDbContext context) : base(context)
    {
        _dbSet = context.Set<Notification>();
        _context = context;
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Отримуємо всі непрочитані сповіщення користувача
        var notifications = await _dbSet
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        if (!notifications.Any())
            return 0;

        // Позначаємо всі сповіщення як прочитані
        foreach (var notification in notifications)
        {
            notification.MarkAsRead();
        }

        // Зберігаємо зміни
        await _context.SaveChangesAsync(cancellationToken);

        return notifications.Count;
    }
}