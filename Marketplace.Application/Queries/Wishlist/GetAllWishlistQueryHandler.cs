using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Wishlist;

public class GetAllWishlistQueryHandler : IRequestHandler<GetAllWishlistQuery, List<WishlistResponse>>
{
    private readonly IWishlistRepository _repository;
    private readonly IMapper _mapper;

    public GetAllWishlistQueryHandler(IWishlistRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<WishlistResponse>> Handle(GetAllWishlistQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<WishlistResponse>>(items);
    }
}
