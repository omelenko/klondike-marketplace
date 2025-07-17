using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Message;

public class GetAllMessageQueryHandler :
    PaginatedQueryHandler<GetAllMessageQuery, Domain.Entities.Message, MessageResponse>,
    IRequestHandler<GetAllMessageQuery, PaginatedResponse<MessageResponse>>
{
    private readonly IMessageRepository _repository;

    public GetAllMessageQueryHandler(
        IMessageRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<MessageResponse>> Handle(GetAllMessageQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Message, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filter = a => a.MessageText.ToLower().Contains(filterLower);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Message, object>>[] {
                m => m.Chat,
                m => m.Sender
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "messages");
    }
}
