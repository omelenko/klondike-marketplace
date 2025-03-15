using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IOrderCouponRepository
{
        Task<OrderCoupon?> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderCoupon>> GetAllAsync();
        Task AddAsync(OrderCoupon orderCoupon);
        Task UpdateAsync(OrderCoupon orderCoupon);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
