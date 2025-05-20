﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Rating;

public class GetUserRatingsQueryHandler :
    PaginatedQueryHandler<GetUserRatingsQuery, Domain.Entities.Rating, RatingResponse>,
    IRequestHandler<GetUserRatingsQuery, PaginatedResponse<RatingResponse>>
{
    private readonly IRatingRepository _repository;

    public GetUserRatingsQueryHandler(
        IRatingRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<RatingResponse>> Handle(GetUserRatingsQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання рейтингів конкретного користувача
        Expression<Func<Domain.Entities.Rating, bool>> filter = r => r.UserId == request.UserId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(r => 
                (r.Comment != null && r.Comment.Contains(request.Filter)) ||
                r.Service.ToString().Contains(request.Filter) ||
                r.DeliveryTime.ToString().Contains(request.Filter) ||
                r.Accuracy.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Rating, object>>[] {
                r => r.Product
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/ratings");
    }
}
