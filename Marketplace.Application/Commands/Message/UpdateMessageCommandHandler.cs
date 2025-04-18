using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class UpdateMessageCommandHandler : IRequestHandler<UpdateMessageCommand, Unit>
{
    private readonly IMessageRepository _repository;
    private readonly IMapper _mapper;

    public UpdateMessageCommandHandler(IMessageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateMessageCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Message with ID {command.Id} not found.");

        item.Update(
            messageText: command.MessageText
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

