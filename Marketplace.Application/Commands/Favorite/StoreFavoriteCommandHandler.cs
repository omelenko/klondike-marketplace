using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Favorite;

public class StoreFavoriteCommandHandler : IRequestHandler<StoreFavoriteCommand, Guid>
{
    private readonly IFavoriteRepository _repository;
    private readonly IMapper _mapper;

    public StoreFavoriteCommandHandler(IFavoriteRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreFavoriteCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Favorite>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

