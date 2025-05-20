﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Analytics;

public record GetSellerCompanyAnalyticsQuery(
    Guid SellerId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<CompanyAnalyticsResponse>;
