﻿using MediatR;

namespace Marketplace.Application.Commands.Review;

public record ModeratorBulkDeleteReviewsCommand(
    List<Guid> ReviewIds
) : IRequest<int>;
