﻿using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Product;

public record UploadSellerProductMetaImageCommand(
    Guid ProductId,
    Guid SellerId,
    IFormFile File
) : IRequest<string>;
