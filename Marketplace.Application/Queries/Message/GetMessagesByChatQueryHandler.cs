using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Message;

public class GetMessagesByChatQueryHandler : IRequestHandler<GetMessagesByChatQuery, PaginatedResponse<MessageResponse>>
{
    private readonly IMessageRepository _repository;
    private readonly IChatRepository _chatRepository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetMessagesByChatQueryHandler(
        IMessageRepository repository,
        IChatRepository chatRepository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _chatRepository = chatRepository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<MessageResponse>> Handle(GetMessagesByChatQuery request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує чат
        var chat = await _chatRepository.GetByIdAsync(request.ChatId, cancellationToken);
        if (chat == null)
            throw new InvalidOperationException($"Chat with ID {request.ChatId} not found.");

        // Базовий фільтр для повідомлень з конкретного чату
        Expression<Func<Domain.Entities.Message, bool>> filter = m => m.ChatId == request.ChatId;
        
        // Додаємо додаткову фільтрацію, якщо вказано
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = m => m.ChatId == request.ChatId && 
                          m.MessageText.Contains(request.Filter);
        }

        // Отримання загальної кількості повідомлень у чаті
        var totalCountQuery = await _repository.GetAllAsync(
            filter: filter,
            cancellationToken: cancellationToken);
        int total = totalCountQuery.Count();

        // Отримання пагінованих даних
        var messages = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page,
            pageSize: request.PageSize,
            cancellationToken: cancellationToken
        );

        var mappedData = _mapper.Map<List<MessageResponse>>(messages);

        // Обчислення метаданих пагінації
        int page = request.Page ?? 1;
        int pageSize = request.PageSize ?? 15;
        int lastPage = (int)Math.Ceiling(total / (double)pageSize);
        int from = ((page - 1) * pageSize) + 1;
        int to = Math.Min(from + pageSize - 1, total);

        // Формування URL-адрес
        var queryParams = new Dictionary<string, string?>
        {
            { "filter", request.Filter },
            { "orderBy", request.OrderBy },
            { "descending", request.Descending.ToString().ToLower() },
            { "pageSize", pageSize.ToString() }
        };

        string BuildUrl(int pageNum) =>
            $"{_baseUrl}/chats/{request.ChatId}/messages?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<MessageResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/chats/{request.ChatId}/messages",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}