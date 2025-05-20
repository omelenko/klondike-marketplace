﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Notification;

public record GetNotificationsByUserIdQuery(
    Guid UserId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<NotificationResponse>(Filter, OrderBy, Descending, Page, PageSize);
