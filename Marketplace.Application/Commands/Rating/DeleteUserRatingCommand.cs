﻿using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record DeleteUserRatingCommand(
    Guid RatingId,
    Guid UserId
) : IRequest<bool>;
