using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetProductBySlugQuery(string Slug) : IRequest<ProductResponse>;
