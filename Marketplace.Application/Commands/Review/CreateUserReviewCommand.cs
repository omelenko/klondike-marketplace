﻿using MediatR;

namespace Marketplace.Application.Commands.Review;

public record CreateUserReviewCommand(
    Guid UserId,
    Guid ProductId,
    Guid RatingId,
    Guid? ParentId,
    string Comment
) : IRequest<Guid>;
