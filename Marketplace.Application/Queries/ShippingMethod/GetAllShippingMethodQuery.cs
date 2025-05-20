using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.ShippingMethod;

public record GetAllShippingMethodQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : PaginatedQuery<ShippingMethodResponse>(Filter, OrderBy, Descending, Page, PageSize);
