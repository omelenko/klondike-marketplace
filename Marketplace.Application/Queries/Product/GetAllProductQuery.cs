using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetAllProductQuery() : IRequest<List<ProductResponse>>;
