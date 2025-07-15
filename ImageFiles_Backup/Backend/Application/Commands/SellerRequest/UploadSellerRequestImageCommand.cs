using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.SellerRequest;

public record UploadSellerRequestImageCommand(
    Guid SellerRequestId,
    IFormFile File,
    string ImageType // "logo" або "meta"
) : IRequest<string>;
