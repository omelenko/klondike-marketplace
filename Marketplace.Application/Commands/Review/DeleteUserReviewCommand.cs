﻿using MediatR;

namespace Marketplace.Application.Commands.Review;

public record DeleteUserReviewCommand(
    Guid ReviewId,
    Guid UserId
) : IRequest<bool>;
