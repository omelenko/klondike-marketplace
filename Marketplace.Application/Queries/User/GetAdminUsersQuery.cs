﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.User;

public record GetAdminUsersQuery(
    string? Search,
    string? Role,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null) : PaginatedQuery<UserResponse>(null, OrderBy, Descending, Page, PageSize);
