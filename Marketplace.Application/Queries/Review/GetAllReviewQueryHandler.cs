using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Review;

public class GetAllReviewQueryHandler :
    PaginatedQueryHandler<GetAllReviewQuery, Domain.Entities.Review, ReviewResponse>,
    IRequestHandler<GetAllReviewQuery, PaginatedResponse<ReviewResponse>>
{
    private readonly IReviewRepository _repository;

    public GetAllReviewQueryHandler(
        IReviewRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ReviewResponse>> Handle(GetAllReviewQuery request, CancellationToken cancellationToken)
    {
        // Створюємо базовий фільтр
        Expression<Func<Domain.Entities.Review, bool>>? filter = null;

        // Спрощений текстовий фільтр - тільки по коментарю та основним полям
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filter = a => a.Comment != null && a.Comment.ToLower().Contains(filterLower);
        }

        // Фільтр по продукту (ID)
        if (request.ProductId.HasValue)
        {
            var productId = request.ProductId.Value;
            if (filter == null)
                filter = a => a.ProductId == productId;
            else
                filter = CombineFilters(filter, a => a.ProductId == productId);
        }

        // Фільтр по користувачу (ID)
        if (request.UserId.HasValue)
        {
            var userId = request.UserId.Value;
            if (filter == null)
                filter = a => a.UserId == userId;
            else
                filter = CombineFilters(filter, a => a.UserId == userId);
        }

        // Отримуємо пагіновані дані з includes
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Review, object>>[] {
                r => r.Product,
                r => r.Rating,
                r => r.User
            }
        );

        // Якщо є додаткові фільтри, застосовуємо їх на клієнті
        var filteredData = pagedResult.Items.AsQueryable();

        // Фільтр по продукту (Slug) - на клієнті
        if (!string.IsNullOrEmpty(request.ProductSlug))
        {
            var slugLower = request.ProductSlug.ToLower();
            filteredData = filteredData.Where(a => a.Product != null &&
                a.Product.Slug.Value.ToLower().Contains(slugLower));
        }

        // Фільтр по користувачу (Email) - на клієнті
        if (!string.IsNullOrEmpty(request.UserEmail))
        {
            var emailLower = request.UserEmail.ToLower();
            filteredData = filteredData.Where(a => a.User != null &&
                a.User.Email.Value.ToLower().Contains(emailLower));
        }

        // Фільтр по мінімальному рейтингу - на клієнті
        if (request.MinRating.HasValue)
        {
            filteredData = filteredData.Where(a => a.Rating != null &&
                (a.Rating.Service + a.Rating.DeliveryTime + a.Rating.Accuracy) / 3.0 >= request.MinRating.Value);
        }

        // Фільтр по максимальному рейтингу - на клієнті
        if (request.MaxRating.HasValue)
        {
            filteredData = filteredData.Where(a => a.Rating != null &&
                (a.Rating.Service + a.Rating.DeliveryTime + a.Rating.Accuracy) / 3.0 <= request.MaxRating.Value);
        }

        // Оновлюємо результат з відфільтрованими даними
        var filteredList = filteredData.ToList();

        // Створюємо новий PagedResult з відфільтрованими даними
        var filteredPagedResult = new Domain.Repositories.PagedResult<Domain.Entities.Review>
        {
            Items = filteredList,
            TotalCount = filteredList.Count,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize
        };

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, filteredPagedResult, "reviews");
    }

    private static Expression<Func<Domain.Entities.Review, bool>> CombineFilters(
        Expression<Func<Domain.Entities.Review, bool>> filter1,
        Expression<Func<Domain.Entities.Review, bool>> filter2)
    {
        var parameter = Expression.Parameter(typeof(Domain.Entities.Review), "a");
        var body1 = Expression.Invoke(filter1, parameter);
        var body2 = Expression.Invoke(filter2, parameter);
        var combined = Expression.AndAlso(body1, body2);
        return Expression.Lambda<Func<Domain.Entities.Review, bool>>(combined, parameter);
    }
}