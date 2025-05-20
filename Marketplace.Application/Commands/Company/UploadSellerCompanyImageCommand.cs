﻿using MediatR;
using Microsoft.AspNetCore.Http;

namespace Marketplace.Application.Commands.Company;

public record UploadSellerCompanyImageCommand(
    Guid UserId,
    IFormFile Image
) : IRequest<string>;
