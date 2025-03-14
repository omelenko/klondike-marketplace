using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IOrderItemRepository
{
        Task<OrderItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderItem>> GetAllAsync();
        Task AddAsync(OrderItem orderItem);
        Task UpdateAsync(OrderItem orderItem);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
