﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.SellerRequest;

public class GetPendingSellerRequestsQueryHandler :
    PaginatedQueryHandler<GetPendingSellerRequestsQuery, Domain.Entities.SellerRequest, DetailedSellerRequestResponse>,
    IRequestHandler<GetPendingSellerRequestsQuery, PaginatedResponse<DetailedSellerRequestResponse>>
{
    private readonly ISellerRequestRepository _repository;

    public GetPendingSellerRequestsQueryHandler(
        ISellerRequestRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<DetailedSellerRequestResponse>> Handle(GetPendingSellerRequestsQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання запитів, які очікують на модерацію
        Expression<Func<Domain.Entities.SellerRequest, bool>> filter = sr => sr.Status == RequestStatus.Pending;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(sr =>
                sr.AdditionalInformation.Contains(request.Filter) ||
                sr.User.Username.Contains(request.Filter) ||
                sr.User.Email.Value.Contains(request.Filter) ||
                sr.Company.Name.Contains(request.Filter) ||
                sr.Company.Slug.Value.Contains(request.Filter) ||
                sr.Company.Description.Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt",
            descending: request.OrderBy == null ? true : request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.SellerRequest, object>>[] {
                sr => sr.User,
                sr => sr.Company
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "api/moderators/seller-requests");
    }
}
