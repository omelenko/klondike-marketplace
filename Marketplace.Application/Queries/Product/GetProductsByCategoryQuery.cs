using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetProductsByCategoryQuery(
    Guid CategoryId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : IRequest<PaginatedResponse<ProductResponse>>;