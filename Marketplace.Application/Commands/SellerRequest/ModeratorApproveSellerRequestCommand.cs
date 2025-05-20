﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record ModeratorApproveSellerRequestCommand(
    Guid RequestId,
    Guid ModeratorId
) : IRequest<bool>;
