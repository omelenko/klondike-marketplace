﻿using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record UpdateUserRatingCommand(
    Guid RatingId,
    Guid UserId,
    int? Service = null,
    int? DeliveryTime = null,
    int? Accuracy = null,
    string? Comment = null
) : IRequest<bool>;
