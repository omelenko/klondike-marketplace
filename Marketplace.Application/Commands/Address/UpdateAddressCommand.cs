using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Commands.Address;

public record UpdateAddressCommand(
        Guid Id,
        string? Region,
        string? City,
        string? Street,
        string? PostalCode,
        Guid? UserId = null
    ) : IRequest<AddressResponse>;
