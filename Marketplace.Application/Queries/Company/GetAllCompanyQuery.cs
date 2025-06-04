using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Company;

public record GetAllCompanyQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    bool? IsApproved = null,
    bool? IsFeatured = null
    ) : PaginatedQuery<CompanyResponse>(Filter, OrderBy, Descending, Page, PageSize);
