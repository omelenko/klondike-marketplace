using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Category;

public record GetCategoryQuery(Guid Id) : IRequest<CategoryResponse>;
