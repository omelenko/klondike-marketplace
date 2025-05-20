﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Chat;

public class GetUserChatQueryHandler : IRequestHandler<GetUserChatQuery, ChatResponse>
{
    private readonly IChatRepository _repository;
    private readonly IMapper _mapper;

    public GetUserChatQueryHandler(IChatRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ChatResponse> Handle(GetUserChatQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо чат за ID
        var chat = await _repository.GetByIdAsync(
            request.ChatId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.Chat, object>>[] {
                c => c.Buyer,
                c => c.Seller,
                c => c.Company
            });
        
        // Перевіряємо, чи чат існує і чи користувач є учасником чату
        if (chat == null || (chat.BuyerId != request.UserId && chat.SellerId != request.UserId))
            return null;

        return _mapper.Map<ChatResponse>(chat);
    }
}
