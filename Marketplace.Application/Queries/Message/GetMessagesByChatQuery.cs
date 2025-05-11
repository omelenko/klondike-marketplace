using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Message;

public record GetMessagesByChatQuery(
    Guid ChatId,
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : IRequest<PaginatedResponse<MessageResponse>>;