using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Address;

public record GetAddressQuery(Guid Id) : IRequest<AddressResponse>;
