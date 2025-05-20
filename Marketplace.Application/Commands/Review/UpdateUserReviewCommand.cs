﻿using MediatR;

namespace Marketplace.Application.Commands.Review;

public record UpdateUserReviewCommand(
    Guid ReviewId,
    Guid UserId,
    string Comment
) : IRequest<bool>;
