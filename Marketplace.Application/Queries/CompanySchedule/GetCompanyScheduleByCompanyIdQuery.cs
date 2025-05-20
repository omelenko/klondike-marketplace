﻿﻿using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.CompanySchedule;

public record GetCompanyScheduleByCompanyIdQuery(
    Guid CompanyId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<CompanyScheduleResponse>(Filter, OrderBy, Descending, Page, PageSize);
