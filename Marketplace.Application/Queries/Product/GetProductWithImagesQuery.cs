using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Product;

public record GetProductWithImagesQuery(Guid Id) : IRequest<ProductWithImagesResponse>;
