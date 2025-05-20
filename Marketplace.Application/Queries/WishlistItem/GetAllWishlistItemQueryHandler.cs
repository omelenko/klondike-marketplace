using System.Linq.Expressions;
using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Queries.WishlistItem;

public class GetAllWishlistItemQueryHandler :
    PaginatedQueryHandler<GetAllWishlistItemQuery, Domain.Entities.WishlistItem, WishlistItemResponse>,
    IRequestHandler<GetAllWishlistItemQuery, PaginatedResponse<WishlistItemResponse>>
{
    private readonly IWishlistItemRepository _repository;

    public GetAllWishlistItemQueryHandler(
        IWishlistItemRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<WishlistItemResponse>> Handle(GetAllWishlistItemQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.WishlistItem, bool>>? filter = null;

        // Якщо вказано WishlistId, фільтруємо за ним
        if (request.WishlistId.HasValue)
        {
            if (!string.IsNullOrEmpty(request.Filter))
            {
                filter = a => a.WishlistId == request.WishlistId.Value && (
                    a.Wishlist.Name.Contains(request.Filter) ||
                    a.Wishlist.User.Username!.Contains(request.Filter) ||
                    a.Wishlist.User.Email.Value.Contains(request.Filter) ||
                    a.Wishlist.User.Birthday.ToString()!.Contains(request.Filter) ||
                    a.Product.Slug.Value.Contains(request.Filter) ||
                    a.Product.Name.Contains(request.Filter) ||
                    a.Product.Status.ToString().Contains(request.Filter) ||
                    a.Product.Description.Contains(request.Filter) ||
                    a.Product.Company.Name.Contains(request.Filter) ||
                    a.Product.Company.Slug.Value.Contains(request.Filter) ||
                    a.Product.Company.Address.City.Contains(request.Filter) ||
                    a.Product.Company.Address.Region.Contains(request.Filter)
                );
            }
            else
            {
                filter = a => a.WishlistId == request.WishlistId.Value;
            }
        }
        else if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Wishlist.Name.Contains(request.Filter) ||
                    a.Wishlist.User.Username!.Contains(request.Filter) ||
                    a.Wishlist.User.Email.Value.Contains(request.Filter) ||
                    a.Wishlist.User.Birthday.ToString()!.Contains(request.Filter) ||
                    a.Product.Slug.Value.Contains(request.Filter) ||
                    a.Product.Name.Contains(request.Filter) ||
                    a.Product.Status.ToString().Contains(request.Filter) ||
                    a.Product.Description.Contains(request.Filter) ||
                    a.Product.Company.Name.Contains(request.Filter) ||
                    a.Product.Company.Slug.Value.Contains(request.Filter) ||
                    a.Product.Company.Address.City.Contains(request.Filter) ||
                    a.Product.Company.Address.Region.Contains(request.Filter) ||
                    a.Product.Company.Address.Street.Contains(request.Filter) ||
                    a.Product.Company.Address.PostalCode.Contains(request.Filter) ||
                    a.Product.Company.ContactEmail.Value.Contains(request.Filter) ||
                    a.Product.Company.ContactPhone.Value.Contains(request.Filter) ||
                    a.Product.Company.Description.Contains(request.Filter) ||
                    a.Product.Category.Name.Contains(request.Filter) ||
                    a.Product.Category.Slug.Value.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.WishlistItem, object>>[] {
                wi => wi.Wishlist,
                wi => wi.Product,
                wi => wi.Product.Company,
                wi => wi.Product.Category
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "wishlistitems");
    }
}