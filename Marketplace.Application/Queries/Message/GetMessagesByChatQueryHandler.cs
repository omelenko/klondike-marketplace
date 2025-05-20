using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Message;

public class GetMessagesByChatQueryHandler :
    PaginatedQueryHandler<GetMessagesByChatQuery, Domain.Entities.Message, MessageResponse>,
    IRequestHandler<GetMessagesByChatQuery, PaginatedResponse<MessageResponse>>
{
    private readonly IMessageRepository _repository;
    private readonly IChatRepository _chatRepository;

    public GetMessagesByChatQueryHandler(
        IMessageRepository repository,
        IChatRepository chatRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
        _chatRepository = chatRepository;
    }

    public async Task<PaginatedResponse<MessageResponse>> Handle(GetMessagesByChatQuery request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує чат
        var chat = await _chatRepository.GetByIdAsync(request.ChatId, cancellationToken);
        if (chat == null)
            throw new InvalidOperationException($"Chat with ID {request.ChatId} not found.");

        // Створюємо фільтр для повідомлень з конкретного чату
        Expression<Func<Domain.Entities.Message, bool>> filter;

        // Додаємо додаткову фільтрацію, якщо вказано
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = m => m.ChatId == request.ChatId &&
                          m.MessageText.Contains(request.Filter);
        }
        else
        {
            filter = m => m.ChatId == request.ChatId;
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"chats/{request.ChatId}/messages");
    }
}