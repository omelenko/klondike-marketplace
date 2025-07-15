using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Address;

public record GetAddressByIdQuery(Guid Id) : IRequest<AddressResponse>;
