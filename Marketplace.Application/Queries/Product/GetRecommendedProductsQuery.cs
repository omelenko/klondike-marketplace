using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetRecommendedProductsQuery(
    Guid? UserId = null,
    int? Limit = 10,
    string? Status = null
) : IRequest<List<ProductResponse>>;
