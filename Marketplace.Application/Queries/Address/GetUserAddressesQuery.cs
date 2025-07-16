using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Address;

public record GetUserAddressesQuery(Guid UserId) : IRequest<IEnumerable<AddressResponse>>;
