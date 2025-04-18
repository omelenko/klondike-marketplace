using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public class DeleteWishlistItemCommandHandler : IRequestHandler<DeleteWishlistItemCommand, bool>
{
    private readonly IWishlistItemRepository _repository;

    public DeleteWishlistItemCommandHandler(IWishlistItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


