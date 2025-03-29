using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Category;

public record GetAllCategoryQuery() : IRequest<List<CategoryResponse>>;
