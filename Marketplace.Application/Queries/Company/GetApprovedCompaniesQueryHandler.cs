﻿﻿using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Company;

public class GetApprovedCompaniesQueryHandler :
    PaginatedQueryHandler<GetApprovedCompaniesQuery, Domain.Entities.Company, CompanyResponse>,
    IRequestHandler<GetApprovedCompaniesQuery, PaginatedResponse<CompanyResponse>>
{
    private readonly ICompanyRepository _repository;

    public GetApprovedCompaniesQueryHandler(
        ICompanyRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CompanyResponse>> Handle(GetApprovedCompaniesQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для схвалених компаній
        Expression<Func<Domain.Entities.Company, bool>> filter = c => c.ApprovedAt != null;

        // Додаємо додатковий фільтр, якщо він є
        if (!string.IsNullOrEmpty(request.Filter))
        {
            // Використовуємо спеціалізований метод репозиторію для фільтрації
            var companies = await _repository.GetApprovedCompaniesAsync(
                filter: request.Filter,
                orderBy: request.OrderBy,
                descending: request.Descending,
                page: request.Page,
                pageSize: request.PageSize,
                cancellationToken: cancellationToken
            );

            // Отримуємо загальну кількість записів
            int total = await _repository.CountAsync(filter, cancellationToken);

            // Створюємо PagedResult вручну
            var pagedResult = new PagedResult<Domain.Entities.Company>
            {
                Items = companies,
                TotalCount = total,
                Page = request.Page ?? 1,
                PageSize = request.PageSize ?? 15
            };

            // Створення пагінованої відповіді
            return CreatePaginatedResponse(request, pagedResult, "api/companies");
        }
        else
        {
            // Використовуємо новий метод для отримання пагінованих даних
            var pagedResult = await GetPagedDataAsync(
                _repository,
                filter,
                request,
                cancellationToken);

            // Створення пагінованої відповіді
            return CreatePaginatedResponse(request, pagedResult, "api/companies");
        }
    }
}
