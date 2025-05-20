using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.Message;

public record GetMessagesByChatQuery(
    Guid ChatId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : PaginatedQuery<MessageResponse>(Filter, OrderBy, Descending, Page, PageSize);