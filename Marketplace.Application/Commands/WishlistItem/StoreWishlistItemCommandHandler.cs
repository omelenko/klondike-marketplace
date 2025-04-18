using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.WishlistItem;

public class StoreWishlistItemCommandHandler : IRequestHandler<StoreWishlistItemCommand, Guid>
{
    private readonly IWishlistItemRepository _repository;
    private readonly IMapper _mapper;

    public StoreWishlistItemCommandHandler(IWishlistItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.WishlistItem>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

