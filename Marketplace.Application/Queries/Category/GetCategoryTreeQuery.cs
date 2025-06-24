using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Category;

public record GetCategoryTreeQuery(
    string? Filter = null
) : IRequest<IEnumerable<CategoryTreeResponse>>;
