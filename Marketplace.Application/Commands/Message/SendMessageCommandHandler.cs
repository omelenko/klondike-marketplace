﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, Guid>
{
    private readonly IMessageRepository _messageRepository;
    private readonly IChatRepository _chatRepository;

    public SendMessageCommandHandler(
        IMessageRepository messageRepository,
        IChatRepository chatRepository)
    {
        _messageRepository = messageRepository;
        _chatRepository = chatRepository;
    }

    public async Task<Guid> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує чат
        var chat = await _chatRepository.GetByIdAsync(request.ChatId, cancellationToken);
        if (chat == null)
            throw new InvalidOperationException($"Чат з ID {request.ChatId} не знайдений.");

        // Перевіряємо, чи користувач є учасником чату
        if (chat.BuyerId != request.UserId && chat.SellerId != request.UserId)
            throw new UnauthorizedAccessException($"Користувач з ID {request.UserId} не є учасником чату з ID {request.ChatId}.");

        // Створюємо нове повідомлення
        var message = new Domain.Entities.Message(
            request.ChatId,
            request.UserId,
            request.MessageText
        );

        // Зберігаємо повідомлення
        await _messageRepository.AddAsync(message, cancellationToken);

        return message.Id;
    }
}
