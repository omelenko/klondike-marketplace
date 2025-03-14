using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IPaymentRepository
{
        Task<Payment?> GetByIdAsync(Guid id);
        Task<IEnumerable<Payment>> GetAllAsync();
        Task AddAsync(Payment companySchedule);
        Task UpdateAsync(Payment companySchedule);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
