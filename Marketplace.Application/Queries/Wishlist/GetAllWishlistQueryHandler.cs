using System.Linq.Expressions;
using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Queries.Wishlist;

public class GetAllWishlistQueryHandler :
    PaginatedQueryHandler<GetAllWishlistQuery, Domain.Entities.Wishlist, WishlistResponse>,
    IRequestHandler<GetAllWishlistQuery, PaginatedResponse<WishlistResponse>>
{
    private readonly IWishlistRepository _repository;

    public GetAllWishlistQueryHandler(
        IWishlistRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<WishlistResponse>> Handle(GetAllWishlistQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Wishlist, bool>>? filter = null;

        // Якщо вказано UserId, фільтруємо за ним
        if (request.UserId.HasValue)
        {
            if (!string.IsNullOrEmpty(request.Filter))
            {
                filter = a => a.UserId == request.UserId.Value && (
                    a.Name.Contains(request.Filter) ||
                    a.User.Username!.Contains(request.Filter) ||
                    a.User.Email.Value.Contains(request.Filter) ||
                    a.User.Birthday.ToString()!.Contains(request.Filter)
                );
            }
            else
            {
                filter = a => a.UserId == request.UserId.Value;
            }
        }
        else if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Name.Contains(request.Filter) ||
                    a.User.Username!.Contains(request.Filter) ||
                    a.User.Email.Value.Contains(request.Filter) ||
                    a.User.Birthday.ToString()!.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: w => w.User
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "wishlists");
    }
}
