using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IShippingMethodRepository
{
        Task<ShippingMethod?> GetByIdAsync(Guid id);
        Task<IEnumerable<ShippingMethod>> GetAllAsync();
        Task AddAsync(ShippingMethod shippingMethod);
        Task UpdateAsync(ShippingMethod shippingMethod);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
