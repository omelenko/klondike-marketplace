﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record ModeratorBulkRejectSellerRequestsCommand(
    List<Guid> RequestIds,
    Guid ModeratorId
) : IRequest<int>;
