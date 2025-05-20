using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Address;

public record GetAllAddressQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null,
    Guid? UserId = null
    ) : PaginatedQuery<AddressResponse>(Filter, OrderBy, Descending, Page, PageSize);
