﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Analytics;

public record GetSellerProductAnalyticsQuery(
    Guid SellerId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<ProductAnalyticsResponse>;
