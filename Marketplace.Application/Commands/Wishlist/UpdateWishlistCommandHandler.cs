using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public class UpdateWishlistCommandHandler : IRequestHandler<UpdateWishlistCommand, Unit>
{
    private readonly IWishlistRepository _repository;
    private readonly IMapper _mapper;

    public UpdateWishlistCommandHandler(IWishlistRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateWishlistCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Wishlist with ID {command.Id} not found.");

        item.Update(
            name: command.Name
        );


        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

