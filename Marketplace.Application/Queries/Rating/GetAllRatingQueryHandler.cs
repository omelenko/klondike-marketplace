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
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Rating, bool>>? filter = null;

        // Створюємо список умов фільтрації
        var filterConditions = new List<Expression<Func<Domain.Entities.Rating, bool>>>();

        // Загальний текстовий фільтр
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filterConditions.Add(a => a.Product.Slug.Value.Contains(request.Filter) ||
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
                    a.Product.Category.Slug.Value.Contains(request.Filter) ||
                    a.Accuracy.ToString().Contains(request.Filter) ||
                    a.DeliveryTime.ToString().Contains(request.Filter) ||
                    a.Service.ToString().Contains(request.Filter) ||
                    a.Comment!.Contains(request.Filter) ||
                    a.User.Email.Value.Contains(request.Filter) ||
                    a.User.FirstName.Contains(request.Filter) ||
                    a.User.LastName.Contains(request.Filter));
        }

        // Фільтр по середньому рейтингу
        if (request.MinRating.HasValue)
        {
            filterConditions.Add(a => (a.Service + a.DeliveryTime + a.Accuracy) / 3.0 >= request.MinRating.Value);
        }

        if (request.MaxRating.HasValue)
        {
            filterConditions.Add(a => (a.Service + a.DeliveryTime + a.Accuracy) / 3.0 <= request.MaxRating.Value);
        }

        // Фільтри по окремих рейтингах
        if (request.MinService.HasValue)
        {
            filterConditions.Add(a => a.Service >= request.MinService.Value);
        }

        if (request.MaxService.HasValue)
        {
            filterConditions.Add(a => a.Service <= request.MaxService.Value);
        }

        if (request.MinDeliveryTime.HasValue)
        {
            filterConditions.Add(a => a.DeliveryTime >= request.MinDeliveryTime.Value);
        }

        if (request.MaxDeliveryTime.HasValue)
        {
            filterConditions.Add(a => a.DeliveryTime <= request.MaxDeliveryTime.Value);
        }

        if (request.MinAccuracy.HasValue)
        {
            filterConditions.Add(a => a.Accuracy >= request.MinAccuracy.Value);
        }

        if (request.MaxAccuracy.HasValue)
        {
            filterConditions.Add(a => a.Accuracy <= request.MaxAccuracy.Value);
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
                Expression.Lambda<Func<Domain.Entities.Rating, bool>>(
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
            includes: new Expression<Func<Domain.Entities.Rating, object>>[] {
                r => r.Product,
                r => r.Product.Company,
                r => r.Product.Category,
                r => r.User
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "ratings");
    }
}
