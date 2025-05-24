﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record ModeratorRejectProductCommand(
    Guid ProductId,
    string Reason
) : IRequest<bool>;
