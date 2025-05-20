﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record ModeratorBulkRejectProductsCommand(
    List<Guid> ProductIds,
    string Reason
) : IRequest<int>;
