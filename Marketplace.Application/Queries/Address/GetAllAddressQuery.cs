using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Address;

public record GetAllAddressQuery() : IRequest<List<AddressResponse>>;
