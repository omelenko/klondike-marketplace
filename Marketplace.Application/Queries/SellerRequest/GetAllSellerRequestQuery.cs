using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.SellerRequest;

public record GetAllSellerRequestQuery(
    string? Filter = null,
    string? Status = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<DetailedSellerRequestResponse>(Filter, OrderBy, Descending, Page, PageSize);
