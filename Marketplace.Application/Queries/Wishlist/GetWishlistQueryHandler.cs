using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Wishlist;

public class GetWishlistQueryHandler : IRequestHandler<GetWishlistQuery, WishlistResponse>
{
    private readonly IWishlistRepository _repository;
    private readonly IWishlistItemRepository _wishlistItemRepository;
    private readonly IMapper _mapper;

    public GetWishlistQueryHandler(IWishlistRepository repository, IWishlistItemRepository wishlistItemRepository, IMapper mapper)
    {
        _wishlistItemRepository = wishlistItemRepository;
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<WishlistResponse> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    {
        var wishlist = await _repository.GetByUserIdAsync(request.Id, cancellationToken);

        // Якщо кошик не знайдено, повертаємо порожній кошик
        if (wishlist == null)
        {
            return new WishlistResponse
            {
                UserId = request.Id // За замовчуванням використовуємо гривню
            };
        }

        // Отримуємо елементи кошика
        var wishlistItems = await _wishlistItemRepository.GetByWishlistIdAsync(wishlist.Id, cancellationToken);

        // Маппимо кошик
        var wishlistResponse = _mapper.Map<WishlistResponse>(wishlist);

        // Маппимо елементи кошика
        var wishlistItemResponses = _mapper.Map<List<WishlistItemResponse>>(wishlistItems);
        wishlistResponse.Items = wishlistItemResponses;

        return wishlistResponse;
    }
}
