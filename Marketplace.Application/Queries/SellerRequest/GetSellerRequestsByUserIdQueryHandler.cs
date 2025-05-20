﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.SellerRequest;

public class GetSellerRequestsByUserIdQueryHandler :
    PaginatedQueryHandler<GetSellerRequestsByUserIdQuery, Domain.Entities.SellerRequest, SellerRequestResponse>,
    IRequestHandler<GetSellerRequestsByUserIdQuery, PaginatedResponse<SellerRequestResponse>>
{
    private readonly ISellerRequestRepository _repository;

    public GetSellerRequestsByUserIdQueryHandler(
        ISellerRequestRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<SellerRequestResponse>> Handle(GetSellerRequestsByUserIdQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання запитів конкретного користувача
        Expression<Func<Domain.Entities.SellerRequest, bool>> filter = sr => sr.UserId == request.UserId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(sr => 
                sr.AdditionalInformation.Contains(request.Filter) ||
                sr.Status.ToString().Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою створення
            descending: request.OrderBy == null ? true : request.Descending, // За замовчуванням від найновіших до найстаріших
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.SellerRequest, object>>[] {
                sr => sr.Company
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/users/me/seller-requests");
    }
}
