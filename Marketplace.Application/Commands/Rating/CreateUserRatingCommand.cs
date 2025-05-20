﻿using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record CreateUserRatingCommand(
    Guid UserId,
    Guid ProductId,
    int Service,
    int DeliveryTime,
    int Accuracy,
    string? Comment
) : IRequest<Guid>;
