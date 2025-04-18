using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.WishlistItem;

public class GetWishlistItemQueryHandler : IRequestHandler<GetWishlistItemQuery, WishlistItemResponse>
{
    private readonly IWishlistItemRepository _repository;
    private readonly IMapper _mapper;

    public GetWishlistItemQueryHandler(IWishlistItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<WishlistItemResponse> Handle(GetWishlistItemQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return null;

        return _mapper.Map<WishlistItemResponse>(item);
    }
}
