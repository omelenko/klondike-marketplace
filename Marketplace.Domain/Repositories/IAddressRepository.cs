using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IAddressRepository
{
    Task<Address?> GetByIdAsync(Guid id);
    Task<IEnumerable<Address>> GetAllAsync();
    Task AddAsync(Address address);
    Task UpdateAsync(Address address);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
