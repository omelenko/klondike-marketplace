﻿using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.ProductImage;

public record UploadSellerProductImageCommand(
    Guid ProductId,
    Guid SellerId,
    IFormFile File,
    int Order
) : IRequest<string>;
