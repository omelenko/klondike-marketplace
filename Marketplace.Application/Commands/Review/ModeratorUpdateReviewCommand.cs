﻿using MediatR;

namespace Marketplace.Application.Commands.Review;

public record ModeratorUpdateReviewCommand(
    Guid Id,
    string Comment
) : IRequest<bool>;
