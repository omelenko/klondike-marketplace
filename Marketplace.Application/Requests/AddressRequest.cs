using MediatR;

namespace Marketplace.Application.Requests;

public record StoreAddressRequest(
        string Region,
        string City,
        string Street,
        string PostalCode
    ) : IRequest<Guid>;



public record UpdateAddressRequest(
        Guid Id,
        string? Region,
        string? City,
        string? Street,
        string? PostalCode
    ) : IRequest<Unit>;
