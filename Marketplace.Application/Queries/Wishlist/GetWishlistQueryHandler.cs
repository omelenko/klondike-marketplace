using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Wishlist;

public class GetWishlistQueryHandler : IRequestHandler<GetWishlistQuery, WishlistResponse>
{
    private readonly IWishlistRepository _repository;
    private readonly IMapper _mapper;

    public GetWishlistQueryHandler(IWishlistRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<WishlistResponse> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<WishlistResponse>(item);
    }
}
