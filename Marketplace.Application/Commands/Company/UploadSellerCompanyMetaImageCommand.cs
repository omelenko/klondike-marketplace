﻿using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Company;

public record UploadSellerCompanyMetaImageCommand(
    Guid UserId,
    IFormFile Image
) : IRequest<string>;
