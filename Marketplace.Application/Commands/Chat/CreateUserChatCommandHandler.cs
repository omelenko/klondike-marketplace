﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Chat;

public class CreateUserChatCommandHandler : IRequestHandler<CreateUserChatCommand, Guid>
{
    private readonly IChatRepository _chatRepository;
    private readonly IUserRepository _userRepository;

    public CreateUserChatCommandHandler(
        IChatRepository chatRepository,
        IUserRepository userRepository)
    {
        _chatRepository = chatRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateUserChatCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує отримувач
        var recipient = await _userRepository.GetByIdAsync(request.RecipientId, cancellationToken);
        if (recipient == null)
            throw new InvalidOperationException($"Користувач з ID {request.RecipientId} не знайдений.");

        // Визначаємо, хто є покупцем, а хто продавцем
        // Припускаємо, що ініціатор чату є покупцем, а отримувач - продавцем
        // В реальному додатку ця логіка може бути складнішою
        var buyerId = request.UserId;
        var sellerId = request.RecipientId;

        // Перевіряємо, чи вже існує чат між цими користувачами
        var existingChats = await _chatRepository.GetAllAsync(
            filter: c => (c.BuyerId == buyerId && c.SellerId == sellerId) || 
                         (c.BuyerId == sellerId && c.SellerId == buyerId),
            cancellationToken: cancellationToken
        );

        var existingChat = existingChats.FirstOrDefault();
        if (existingChat != null)
            return existingChat.Id;

        // Створюємо новий чат
        Domain.Entities.Chat chat;
        if (request.CompanyId.HasValue)
        {
            chat = new Domain.Entities.Chat(sellerId, buyerId, request.CompanyId.Value);
        }
        else
        {
            chat = new Domain.Entities.Chat(sellerId, buyerId);
        }

        await _chatRepository.AddAsync(chat, cancellationToken);
        return chat.Id;
    }
}
