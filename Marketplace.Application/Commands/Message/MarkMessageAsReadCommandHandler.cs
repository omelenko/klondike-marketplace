﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class MarkMessageAsReadCommandHandler : IRequestHandler<MarkMessageAsReadCommand, bool>
{
    private readonly IMessageRepository _messageRepository;
    private readonly IChatRepository _chatRepository;

    public MarkMessageAsReadCommandHandler(
        IMessageRepository messageRepository,
        IChatRepository chatRepository)
    {
        _messageRepository = messageRepository;
        _chatRepository = chatRepository;
    }

    public async Task<bool> Handle(MarkMessageAsReadCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує чат
        var chat = await _chatRepository.GetByIdAsync(request.ChatId, cancellationToken);
        if (chat == null)
            return false;

        // Перевіряємо, чи користувач є учасником чату
        if (chat.BuyerId != request.UserId && chat.SellerId != request.UserId)
            return false;

        // Отримуємо повідомлення
        var message = await _messageRepository.GetByIdAsync(request.MessageId, cancellationToken);
        if (message == null || message.ChatId != request.ChatId)
            return false;

        // Перевіряємо, чи повідомлення не було надіслано поточним користувачем
        // Користувач не може позначати свої повідомлення як прочитані
        if (message.SenderId == request.UserId)
            return false;

        // Якщо повідомлення вже прочитане, повертаємо true
        if (message.IsRead)
            return true;

        // Позначаємо повідомлення як прочитане
        message.Read();
        
        // Зберігаємо зміни
        await _messageRepository.UpdateAsync(message, cancellationToken);
        
        return true;
    }
}
