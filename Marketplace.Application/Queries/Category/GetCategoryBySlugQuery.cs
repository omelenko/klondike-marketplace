using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Category;

public record GetCategoryBySlugQuery(string Slug, string? Include = null) : IRequest<CategoryResponse>;
