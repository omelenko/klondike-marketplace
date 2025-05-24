﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record ModeratorApproveProductCommand(
    Guid ProductId,
    Guid ModeratorId
) : IRequest<bool>;
