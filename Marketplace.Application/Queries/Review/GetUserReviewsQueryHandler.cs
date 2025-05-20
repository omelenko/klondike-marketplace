﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Review;

public class GetUserReviewsQueryHandler :
    PaginatedQueryHandler<GetUserReviewsQuery, Domain.Entities.Review, ReviewResponse>,
    IRequestHandler<GetUserReviewsQuery, PaginatedResponse<ReviewResponse>>
{
    private readonly IReviewRepository _repository;

    public GetUserReviewsQueryHandler(
        IReviewRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ReviewResponse>> Handle(GetUserReviewsQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання відгуків конкретного користувача
        Expression<Func<Domain.Entities.Review, bool>> filter = r => r.UserId == request.UserId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(r => r.Comment.Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Review, object>>[] {
                r => r.Product,
                r => r.Rating
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/reviews");
    }
}
