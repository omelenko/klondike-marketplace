using MediatR;

namespace Marketplace.Application.Commands.Address;

public record StoreAddressCommand(
        string Region,
        string City,
        string Street,
        string PostalCode,
        Guid? UserId = null
    ) : IRequest<Guid>;
