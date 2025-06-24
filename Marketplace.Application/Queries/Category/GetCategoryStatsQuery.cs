using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Category;

public record GetCategoryStatsQuery() : IRequest<CategoryStatsResponse>;
