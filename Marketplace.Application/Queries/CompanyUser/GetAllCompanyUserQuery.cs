using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.CompanyUser;

public record GetAllCompanyUserQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<CompanyUserResponse>(Filter, OrderBy, Descending, Page, PageSize);
