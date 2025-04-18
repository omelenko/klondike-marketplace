using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Notification;

public class UpdateNotificationCommandHandler : IRequestHandler<UpdateNotificationCommand, Unit>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public UpdateNotificationCommandHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateNotificationCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Notification with ID {command.Id} not found.");

        item.Update(
            title: command.Title
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

