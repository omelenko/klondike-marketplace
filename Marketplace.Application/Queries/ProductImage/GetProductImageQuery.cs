using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.ProductImage;

public record GetProductImageQuery(Guid Id) : IRequest<ProductImageResponse>;
