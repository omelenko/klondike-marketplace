using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

interface ICouponRepository
{
        Task<Coupon?> GetByIdAsync(Guid id);
        Task<IEnumerable<Coupon>> GetAllAsync();
        Task AddAsync(Coupon coupon);
        Task UpdateAsync(Coupon coupon);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
