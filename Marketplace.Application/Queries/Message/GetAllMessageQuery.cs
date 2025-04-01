using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Message;

public record GetAllMessageQuery(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
    ) : IRequest<PaginatedResponse<MessageResponse>>;
