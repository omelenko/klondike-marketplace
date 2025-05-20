﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class ModeratorUpdateMessageCommandHandler : IRequestHandler<ModeratorUpdateMessageCommand, bool>
{
    private readonly IMessageRepository _repository;

    public ModeratorUpdateMessageCommandHandler(IMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorUpdateMessageCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var message = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (message == null)
                return false;

            // Оновлюємо повідомлення
            message.Update(request.MessageText);

            await _repository.UpdateAsync(message, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
