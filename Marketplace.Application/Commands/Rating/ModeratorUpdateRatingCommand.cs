﻿using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record ModeratorUpdateRatingCommand(
    Guid Id,
    int? Service,
    int? DeliveryTime,
    int? Accuracy,
    string? Comment
) : IRequest<bool>;
