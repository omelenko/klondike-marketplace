using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.ProductImage;

public record GetProductImageQuery(Guid Id) : IRequest<ProductImageResponse>;
