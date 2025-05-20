﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Chat;

public class GetChatsByUserIdQueryHandler :
    PaginatedQueryHandler<GetChatsByUserIdQuery, Domain.Entities.Chat, ChatResponse>,
    IRequestHandler<GetChatsByUserIdQuery, PaginatedResponse<ChatResponse>>
{
    private readonly IChatRepository _repository;

    public GetChatsByUserIdQueryHandler(
        IChatRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ChatResponse>> Handle(GetChatsByUserIdQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання чатів, де користувач є покупцем або продавцем
        Expression<Func<Domain.Entities.Chat, bool>> filter = c => 
            c.BuyerId == request.UserId || c.SellerId == request.UserId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            // Оскільки в чаті немає прямих полів для фільтрації, можемо фільтрувати за ID
            // В реальному додатку можна було б додати фільтрацію за іменами користувачів або компанії
            filter = filter.And(c => c.Id.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Chat, object>>[] {
                c => c.Buyer,
                c => c.Seller,
                c => c.Company
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/chats");
    }
}
