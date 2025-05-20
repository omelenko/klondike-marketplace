﻿using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface ICartItemRepository : IRepository<CartItem>
{
    Task<IEnumerable<CartItem>> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken = default);
    Task<CartItem?> GetByCartIdAndProductIdAsync(Guid cartId, Guid productId, CancellationToken cancellationToken = default);
    Task DeleteByCartIdAsync(Guid cartId, CancellationToken cancellationToken = default);
}
