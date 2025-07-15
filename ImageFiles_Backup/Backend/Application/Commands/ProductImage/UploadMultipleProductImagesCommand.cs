using Marketplace.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.ProductImage;

public record UploadMultipleProductImagesCommand(
    Guid ProductId,
    IFormFileCollection Files
) : IRequest<List<ProductImageResponse>>;
