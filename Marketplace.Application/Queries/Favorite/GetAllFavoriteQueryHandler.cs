using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Favorite;

public class GetAllFavoriteQueryHandler : IRequestHandler<GetAllFavoriteQuery, List<FavoriteResponse>>
{
    private readonly IFavoriteRepository _repository;
    private readonly IMapper _mapper;

    public GetAllFavoriteQueryHandler(IFavoriteRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<FavoriteResponse>> Handle(GetAllFavoriteQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<FavoriteResponse>>(items);
    }
}
