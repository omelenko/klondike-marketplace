﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record PatchSellerProductCommand(
    Guid ProductId,
    Guid SellerId,
    Dictionary<string, object> PatchData
) : IRequest<bool>;
