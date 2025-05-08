using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class StoreMessageCommandHandler : IRequestHandler<StoreMessageCommand, Guid>
{
    private readonly IMessageRepository _repository;
    private readonly IChatRepository _chatRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public StoreMessageCommandHandler(
        IMessageRepository repository,
        IChatRepository chatRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _repository = repository;
        _chatRepository = chatRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreMessageCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує чат
        var chat = await _chatRepository.GetByIdAsync(request.ChatId, cancellationToken);
        if (chat == null)
            throw new InvalidOperationException($"Чат з ID {request.ChatId} не знайдено.");

        // Перевіряємо, чи існує користувач
        var user = await _userRepository.GetByIdAsync(request.SenderId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"Користувача з ID {request.SenderId} не знайдено.");

        // Перевіряємо, чи має користувач доступ до чату
        if (chat.SellerId != request.SenderId && chat.BuyerId != request.SenderId)
            throw new UnauthorizedAccessException($"Користувач з ID {request.SenderId} не має доступу до чату з ID {request.ChatId}.");

        // Створюємо нове повідомлення
        var message = new Domain.Entities.Message(request.ChatId, request.SenderId, request.MessageText);

        // Зберігаємо повідомлення
        await _repository.AddAsync(message, cancellationToken);

        // Оновлюємо дату останнього повідомлення в чаті
        //chat.LastMessageAt = DateTime.UtcNow;
        //await _chatRepository.UpdateAsync(chat, cancellationToken);

        return message.Id;
    }
}