﻿﻿using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanyUser;

public class GetCompanyUsersByCompanyIdQueryHandler :
    PaginatedQueryHandler<GetCompanyUsersByCompanyIdQuery, Domain.Entities.CompanyUser, CompanyUserResponse>,
    IRequestHandler<GetCompanyUsersByCompanyIdQuery, PaginatedResponse<CompanyUserResponse>>
{
    private readonly ICompanyUserRepository _repository;

    public GetCompanyUsersByCompanyIdQueryHandler(
        ICompanyUserRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CompanyUserResponse>> Handle(GetCompanyUsersByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання користувачів конкретної компанії
        Expression<Func<Domain.Entities.CompanyUser, bool>> filter = cu => cu.CompanyId == request.CompanyId;

        // Використовуємо новий метод для отримання пагінованих даних
        var pagedResult = await GetPagedDataAsync(
            _repository,
            filter,
            request,
            cancellationToken,
            cu => cu.User);  // Включаємо інформацію про користувача

        // Створення пагінованої відповіді
        return CreatePaginatedResponse(request, pagedResult, $"api/admin/companies/{request.CompanyId}/users");
    }
}
