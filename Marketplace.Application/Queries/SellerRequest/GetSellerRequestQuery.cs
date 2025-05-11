using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.SellerRequest;

public record GetSellerRequestQuery(Guid Id) : IRequest<SellerRequestResponse>;
