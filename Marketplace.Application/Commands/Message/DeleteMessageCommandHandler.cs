using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Message;

public class DeleteMessageCommandHandler : IRequestHandler<DeleteMessageCommand, bool>
{
    private readonly IMessageRepository _repository;

    public DeleteMessageCommandHandler(IMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


