using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public class DeleteFavoriteCommandHandler : IRequestHandler<DeleteFavoriteCommand, bool>
{
    private readonly IFavoriteRepository _repository;

    public DeleteFavoriteCommandHandler(IFavoriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteFavoriteCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


