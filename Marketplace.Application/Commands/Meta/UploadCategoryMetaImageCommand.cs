﻿using MediatR;

namespace Marketplace.Application.Commands.Meta;

public record UploadCategoryMetaImageCommand(
    Guid CategoryId,
    byte[] ImageData,
    string FileName,
    string ContentType
) : IRequest<bool>;
