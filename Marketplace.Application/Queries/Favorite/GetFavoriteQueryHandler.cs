using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Favorite;

public class GetFavoriteQueryHandler : IRequestHandler<GetFavoriteQuery, FavoriteResponse>
{
    private readonly IFavoriteRepository _repository;
    private readonly IMapper _mapper;

    public GetFavoriteQueryHandler(IFavoriteRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<FavoriteResponse> Handle(GetFavoriteQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<FavoriteResponse>(item);
    }
}
