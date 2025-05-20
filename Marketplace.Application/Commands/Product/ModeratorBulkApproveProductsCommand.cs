﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record ModeratorBulkApproveProductsCommand(
    List<Guid> ProductIds,
    Guid ModeratorId
) : IRequest<int>;
