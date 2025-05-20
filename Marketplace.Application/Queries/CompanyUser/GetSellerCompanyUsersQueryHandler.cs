﻿using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanyUser;

public class GetSellerCompanyUsersQueryHandler :
    PaginatedQueryHandler<GetSellerCompanyUsersQuery, Domain.Entities.CompanyUser, CompanyUserResponse>,
    IRequestHandler<GetSellerCompanyUsersQuery, PaginatedResponse<CompanyUserResponse>>
{
    private readonly ICompanyUserRepository _companyUserRepository;

    public GetSellerCompanyUsersQueryHandler(
        ICompanyUserRepository companyUserRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _companyUserRepository = companyUserRepository;
    }

    public async Task<PaginatedResponse<CompanyUserResponse>> Handle(GetSellerCompanyUsersQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId && cu.IsOwner,
            cancellationToken: cancellationToken
        );

        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return null;

        // Створюємо фільтр для отримання користувачів конкретної компанії
        Expression<Func<Domain.Entities.CompanyUser, bool>> filter = cu => cu.CompanyId == companyUser.CompanyId;

        // Додаємо додатковий фільтр, якщо він вказаний
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = filter.And(cu =>
                cu.User.Username.Contains(request.Filter) ||
                cu.User.Email.Value.Contains(request.Filter));
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _companyUserRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "User.Username",
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.CompanyUser, object>>[] {
                cu => cu.User
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"api/sellers/me/company/users");
    }
}
