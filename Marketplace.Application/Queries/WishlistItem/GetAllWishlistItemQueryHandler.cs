using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.WishlistItem;

public class GetAllWishlistItemQueryHandler : IRequestHandler<GetAllWishlistItemQuery, List<WishlistItemResponse>>
{
    private readonly IWishlistItemRepository _repository;
    private readonly IMapper _mapper;

    public GetAllWishlistItemQueryHandler(IWishlistItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<WishlistItemResponse>> Handle(GetAllWishlistItemQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<WishlistItemResponse>>(items);
    }
}
