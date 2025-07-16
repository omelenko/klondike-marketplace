using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Chat;

public class GetAllChatQueryHandler :
    PaginatedQueryHandler<GetAllChatQuery, Domain.Entities.Chat, ChatResponse>,
    IRequestHandler<GetAllChatQuery, PaginatedResponse<ChatResponse>>
{
    private readonly IChatRepository _repository;

    public GetAllChatQueryHandler(
        IChatRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ChatResponse>> Handle(GetAllChatQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Chat, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filter = c => (c.Seller.Username != null && c.Seller.Username.ToLower().Contains(filterLower)) ||
                    (c.Buyer.Username != null && c.Buyer.Username.ToLower().Contains(filterLower));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Chat, object>>[] {
                c => c.Seller,
                c => c.Buyer,
                c => c.Messages
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "chats");
    }
}
