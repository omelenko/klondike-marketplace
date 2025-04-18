using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Wishlist;

public class StoreWishlistCommandHandler : IRequestHandler<StoreWishlistCommand, Guid>
{
    private readonly IWishlistRepository _repository;
    private readonly IMapper _mapper;

    public StoreWishlistCommandHandler(IWishlistRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreWishlistCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Wishlist>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

