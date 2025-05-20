using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public class UpdateFavoriteCommandHandler : IRequestHandler<UpdateFavoriteCommand, Unit>
{
    private readonly IFavoriteRepository _repository;
    private readonly IMapper _mapper;

    public UpdateFavoriteCommandHandler(IFavoriteRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateFavoriteCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Улюблений товар з ID {command.Id} не знайдено.");

        // Перевіряємо, чи улюблений товар належить користувачу, якщо UserId вказано
        if (command.UserId.HasValue && item.UserId != command.UserId.Value)
        {
            throw new UnauthorizedAccessException($"Користувач з ID {command.UserId} не має доступу до цього улюбленого товару.");
        }

        if (command.ProductId.HasValue)
        {
            item.Update(productId: command.ProductId.Value);
        }

        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}
