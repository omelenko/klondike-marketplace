using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Favorite;

public class GetAllFavoriteQueryHandler :
    PaginatedQueryHandler<GetAllFavoriteQuery, Domain.Entities.Favorite, FavoriteResponse>,
    IRequestHandler<GetAllFavoriteQuery, PaginatedResponse<FavoriteResponse>>
{
    private readonly IFavoriteRepository _repository;

    public GetAllFavoriteQueryHandler(
        IFavoriteRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<FavoriteResponse>> Handle(GetAllFavoriteQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Favorite, bool>>? filter = null;

        // Якщо вказано UserId, фільтруємо за ним
        if (request.UserId.HasValue)
        {
            if (!string.IsNullOrEmpty(request.Filter))
            {
                var userId = request.UserId.Value; // Зберігаємо значення для використання в замиканні
                filter = f => f.UserId == userId && (
                    f.Product.Name.Contains(request.Filter) ||
                    f.Product.Slug.Value.Contains(request.Filter) ||
                    f.Product.Description.Contains(request.Filter) ||
                    f.Product.Company.Name.Contains(request.Filter)
                );
            }
            else
            {
                filter = f => f.UserId == request.UserId.Value;
            }
        }
        // Якщо UserId не вказано, але є текстовий фільтр
        else if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = f => f.Product.Name.Contains(request.Filter) ||
                f.Product.Slug.Value.Contains(request.Filter) ||
                f.Product.Description.Contains(request.Filter) ||
                f.Product.Company.Name.Contains(request.Filter) ||
                f.User.Username!.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Favorite, object>>[] {
                f => f.User,
                f => f.Product,
                f => f.Product.Company
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "favorites");
    }
}
