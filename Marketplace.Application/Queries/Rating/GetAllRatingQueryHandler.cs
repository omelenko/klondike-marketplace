using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Rating;

public class GetAllRatingQueryHandler :
    PaginatedQueryHandler<GetAllRatingQuery, Domain.Entities.Rating, RatingResponse>,
    IRequestHandler<GetAllRatingQuery, PaginatedResponse<RatingResponse>>
{
    private readonly IRatingRepository _repository;

    public GetAllRatingQueryHandler(
        IRatingRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<RatingResponse>> Handle(GetAllRatingQuery request, CancellationToken cancellationToken)
    {
        // Створюємо базовий фільтр
        Expression<Func<Domain.Entities.Rating, bool>>? filter = null;

        // Спрощений текстовий фільтр - тільки по коментарю (нечутливий до регістру)
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filter = a => a.Comment != null && a.Comment.ToLower().Contains(filterLower);
        }

        // Фільтри по рейтингах - застосовуємо на рівні БД
        if (request.MinRating.HasValue)
        {
            if (filter == null)
                filter = a => (a.Service + a.DeliveryTime + a.Accuracy) / 3.0 >= request.MinRating.Value;
            else
                filter = CombineFilters(filter, a => (a.Service + a.DeliveryTime + a.Accuracy) / 3.0 >= request.MinRating.Value);
        }

        if (request.MaxRating.HasValue)
        {
            if (filter == null)
                filter = a => (a.Service + a.DeliveryTime + a.Accuracy) / 3.0 <= request.MaxRating.Value;
            else
                filter = CombineFilters(filter, a => (a.Service + a.DeliveryTime + a.Accuracy) / 3.0 <= request.MaxRating.Value);
        }

        // Фільтри по окремих рейтингах
        if (request.MinService.HasValue)
        {
            if (filter == null)
                filter = a => a.Service >= request.MinService.Value;
            else
                filter = CombineFilters(filter, a => a.Service >= request.MinService.Value);
        }

        if (request.MaxService.HasValue)
        {
            if (filter == null)
                filter = a => a.Service <= request.MaxService.Value;
            else
                filter = CombineFilters(filter, a => a.Service <= request.MaxService.Value);
        }

        if (request.MinDeliveryTime.HasValue)
        {
            if (filter == null)
                filter = a => a.DeliveryTime >= request.MinDeliveryTime.Value;
            else
                filter = CombineFilters(filter, a => a.DeliveryTime >= request.MinDeliveryTime.Value);
        }

        if (request.MaxDeliveryTime.HasValue)
        {
            if (filter == null)
                filter = a => a.DeliveryTime <= request.MaxDeliveryTime.Value;
            else
                filter = CombineFilters(filter, a => a.DeliveryTime <= request.MaxDeliveryTime.Value);
        }

        if (request.MinAccuracy.HasValue)
        {
            if (filter == null)
                filter = a => a.Accuracy >= request.MinAccuracy.Value;
            else
                filter = CombineFilters(filter, a => a.Accuracy >= request.MinAccuracy.Value);
        }

        if (request.MaxAccuracy.HasValue)
        {
            if (filter == null)
                filter = a => a.Accuracy <= request.MaxAccuracy.Value;
            else
                filter = CombineFilters(filter, a => a.Accuracy <= request.MaxAccuracy.Value);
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

        // Визначаємо правильне поле для сортування
        string? actualOrderBy = request.OrderBy;
        if (!string.IsNullOrEmpty(request.OrderBy))
        {
            actualOrderBy = request.OrderBy switch
            {
                "AverageRating" => null, // Будемо сортувати в пам'яті
                "ProductName" => null,   // Будемо сортувати в пам'яті
                "Username" => null,      // Будемо сортувати в пам'яті
                "UserName" => null,      // Будемо сортувати в пам'яті
                _ => request.OrderBy
            };
        }

        // Отримуємо пагіновані дані з includes
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: actualOrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Rating, object>>[] {
                r => r.Product,
                r => r.Product.Company,
                r => r.Product.Category,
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

        // Оновлюємо результат з відфільтрованими даними
        var filteredList = filteredData.ToList();

        // Застосовуємо сортування в пам'яті для обчислюваних полів
        if (!string.IsNullOrEmpty(request.OrderBy))
        {
            filteredList = request.OrderBy switch
            {
                "AverageRating" => request.Descending
                    ? filteredList.OrderByDescending(r => (r.Service + r.DeliveryTime + r.Accuracy) / 3.0).ToList()
                    : filteredList.OrderBy(r => (r.Service + r.DeliveryTime + r.Accuracy) / 3.0).ToList(),
                "ProductName" => request.Descending
                    ? filteredList.OrderByDescending(r => r.Product?.Name ?? "").ToList()
                    : filteredList.OrderBy(r => r.Product?.Name ?? "").ToList(),
                "Username" or "UserName" => request.Descending
                    ? filteredList.OrderByDescending(r => r.User?.FirstName ?? "").ToList()
                    : filteredList.OrderBy(r => r.User?.FirstName ?? "").ToList(),
                _ => filteredList
            };
        }

        // Створюємо новий PagedResult з відфільтрованими даними
        var filteredPagedResult = new Domain.Repositories.PagedResult<Domain.Entities.Rating>
        {
            Items = filteredList,
            TotalCount = filteredList.Count,
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize
        };

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, filteredPagedResult, "ratings");
    }

    private static Expression<Func<Domain.Entities.Rating, bool>> CombineFilters(
        Expression<Func<Domain.Entities.Rating, bool>> filter1,
        Expression<Func<Domain.Entities.Rating, bool>> filter2)
    {
        var parameter = Expression.Parameter(typeof(Domain.Entities.Rating), "a");
        var body1 = Expression.Invoke(filter1, parameter);
        var body2 = Expression.Invoke(filter2, parameter);
        var combined = Expression.AndAlso(body1, body2);
        return Expression.Lambda<Func<Domain.Entities.Rating, bool>>(combined, parameter);
    }
}
