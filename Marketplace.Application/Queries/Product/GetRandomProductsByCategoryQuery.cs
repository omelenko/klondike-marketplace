using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetRandomProductsByCategoryQuery(
    Guid CategoryId,
    int? Count = null,
    string? Status = null
) : IRequest<List<ProductResponse>>;
