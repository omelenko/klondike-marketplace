﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record ModeratorBulkApproveSellerRequestsCommand(
    List<Guid> RequestIds,
    Guid ModeratorId
) : IRequest<int>;
