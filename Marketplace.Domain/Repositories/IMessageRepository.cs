using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IMessageRepository
{
        Task<Message?> GetByIdAsync(Guid id);
        Task<IEnumerable<Message>> GetAllAsync();
        Task AddAsync(Message message);
        Task UpdateAsync(Message message);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
