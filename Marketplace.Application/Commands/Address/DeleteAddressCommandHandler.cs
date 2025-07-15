using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Commands.Address;

public class DeleteAddressCommandHandler : IRequestHandler<DeleteAddressCommand, bool>
{
    private readonly IAddressRepository _repository;
    private readonly MarketplaceDbContext _context;

    public DeleteAddressCommandHandler(IAddressRepository repository, MarketplaceDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<bool> Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        // Перевіряємо, чи адреса належить користувачу, якщо UserId вказано
        if (request.UserId.HasValue && item.UserId.HasValue && item.UserId.Value != request.UserId.Value)
        {
            throw new UnauthorizedAccessException($"User with ID {request.UserId} is not authorized to delete this address.");
        }

        // Перевіряємо, чи адреса використовується в замовленнях
        var hasOrders = await _context.Orders
            .AnyAsync(o => o.ShippingAddressId == request.Id, cancellationToken);

        if (hasOrders)
        {
            throw new InvalidOperationException("Cannot delete address that is used in orders. Please update or cancel the orders first.");
        }

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


