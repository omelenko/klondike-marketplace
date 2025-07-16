using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;
public interface IAddressRepository : IRepository<Address>
{
    Task<IEnumerable<Address>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}

