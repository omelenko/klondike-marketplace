using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetTopProductsQuery(
    string? CategorySlug = null,
    int? Limit = 10,
    string? OrderBy = "Sales",
    bool Descending = true,
    string? Status = null
) : IRequest<List<ProductResponse>>;
