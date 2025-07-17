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

        // Додаємо додатковий фільтр, якщо він є (нечутливий до регістру)
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var searchTerm = request.Filter.ToLower();
            Expression<Func<Domain.Entities.Company, bool>> textFilter = c =>
                c.Name.ToLower().Contains(searchTerm) ||
                c.Description.ToLower().Contains(searchTerm) ||
                c.Address.City.ToLower().Contains(searchTerm) ||
                c.Address.Region.ToLower().Contains(searchTerm) ||
                c.Address.Street.ToLower().Contains(searchTerm) ||
                c.Address.PostalCode.ToLower().Contains(searchTerm);

            filter = CombineFilters(filter, textFilter);
        }

        // Використовуємо стандартний метод для отримання пагінованих даних
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "Name", // За замовчуванням сортуємо по назві
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створення пагінованої відповіді
        return CreatePaginatedResponse(request, pagedResult, "api/companies");
    }

    private static Expression<Func<Domain.Entities.Company, bool>> CombineFilters(
        Expression<Func<Domain.Entities.Company, bool>> filter1,
        Expression<Func<Domain.Entities.Company, bool>> filter2)
    {
        var parameter = Expression.Parameter(typeof(Domain.Entities.Company), "c");
        var body1 = Expression.Invoke(filter1, parameter);
        var body2 = Expression.Invoke(filter2, parameter);
        var combined = Expression.AndAlso(body1, body2);
        return Expression.Lambda<Func<Domain.Entities.Company, bool>>(combined, parameter);
    }
}
