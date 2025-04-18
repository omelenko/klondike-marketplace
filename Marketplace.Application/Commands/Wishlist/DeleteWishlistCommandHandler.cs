using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public class DeleteWishlistCommandHandler : IRequestHandler<DeleteWishlistCommand, bool>
{
    private readonly IWishlistRepository _repository;

    public DeleteWishlistCommandHandler(IWishlistRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteWishlistCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


