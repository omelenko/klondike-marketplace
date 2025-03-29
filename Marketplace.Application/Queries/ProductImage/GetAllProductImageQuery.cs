using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.ProductImage;

public record GetAllProductImageQuery() : IRequest<List<ProductImageResponse>>;
