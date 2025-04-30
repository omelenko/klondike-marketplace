using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Category;

public record GetCategoryBySlugQuery(string Slug) : IRequest<CategoryResponse>;
