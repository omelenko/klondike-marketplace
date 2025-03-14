using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IOrderRepository
{
        Task<Order?> GetByIdAsync(Guid id);
        Task<IEnumerable<Order>> GetAllAsync();
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
