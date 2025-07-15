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
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Review, bool>>? filter = null;

        // Створюємо список умов фільтрації
        var filterConditions = new List<Expression<Func<Domain.Entities.Review, bool>>>();

        // Спрощений текстовий фільтр - тільки по коментарю
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filterConditions.Add(a => a.Comment!.Contains(request.Filter));
        }

        // Фільтр по мінімальному рейтингу
        if (request.MinRating.HasValue)
        {
            filterConditions.Add(a => (a.Rating.Service + a.Rating.DeliveryTime + a.Rating.Accuracy) / 3.0 >= request.MinRating.Value);
        }

        // Фільтр по максимальному рейтингу
        if (request.MaxRating.HasValue)
        {
            filterConditions.Add(a => (a.Rating.Service + a.Rating.DeliveryTime + a.Rating.Accuracy) / 3.0 <= request.MaxRating.Value);
        }

        // Фільтр по продукту (ID)
        if (request.ProductId.HasValue)
        {
            filterConditions.Add(a => a.ProductId == request.ProductId.Value);
        }

        // Фільтр по продукту (Slug)
        if (!string.IsNullOrEmpty(request.ProductSlug))
        {
            filterConditions.Add(a => a.Product.Slug.Value == request.ProductSlug);
        }

        // Фільтр по користувачу (ID)
        if (request.UserId.HasValue)
        {
            filterConditions.Add(a => a.UserId == request.UserId.Value);
        }

        // Фільтр по користувачу (Email)
        if (!string.IsNullOrEmpty(request.UserEmail))
        {
            filterConditions.Add(a => a.User.Email.Value == request.UserEmail);
        }

        // Об'єднуємо всі умови через AND
        if (filterConditions.Any())
        {
            filter = filterConditions.Aggregate((expr1, expr2) =>
                Expression.Lambda<Func<Domain.Entities.Review, bool>>(
                    Expression.AndAlso(expr1.Body, expr2.Body),
                    expr1.Parameters));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Review, object>>[] {
                r => r.Product,
                r => r.Product.Company,
                r => r.Product.Category,
                r => r.Rating,
                r => r.User
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "reviews");
    }
}