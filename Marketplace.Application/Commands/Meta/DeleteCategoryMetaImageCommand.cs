﻿using MediatR;

namespace Marketplace.Application.Commands.Meta;

public record DeleteCategoryMetaImageCommand(
    Guid CategoryId
) : IRequest<bool>;
