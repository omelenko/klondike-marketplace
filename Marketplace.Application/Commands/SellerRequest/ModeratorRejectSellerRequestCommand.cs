﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record ModeratorRejectSellerRequestCommand(
    Guid RequestId,
    Guid ModeratorId
) : IRequest<bool>;
