using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

interface IPaymentRepository
{
        Task<Payment?> GetByIdAsync(Guid id);
        Task<IEnumerable<Payment>> GetAllAsync();
        Task AddAsync(Payment payment);
        Task UpdateAsync(Payment payment);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
