using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Product;

public record GetProductQuery(Guid Id) : IRequest<ProductResponse>;
