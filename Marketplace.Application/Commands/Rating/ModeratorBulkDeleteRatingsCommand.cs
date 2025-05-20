﻿using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record ModeratorBulkDeleteRatingsCommand(
    List<Guid> RatingIds
) : IRequest<int>;
