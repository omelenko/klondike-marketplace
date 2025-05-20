﻿using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanySchedule;

public class GetCompanyScheduleByCompanySlugQueryHandler :
    PaginatedQueryHandler<GetCompanyScheduleByCompanySlugQuery, Domain.Entities.CompanySchedule, CompanyScheduleResponse>,
    IRequestHandler<GetCompanyScheduleByCompanySlugQuery, PaginatedResponse<CompanyScheduleResponse>>
{
    private readonly ICompanyScheduleRepository _scheduleRepository;
    private readonly ICompanyRepository _companyRepository;

    public GetCompanyScheduleByCompanySlugQueryHandler(
        ICompanyScheduleRepository scheduleRepository,
        ICompanyRepository companyRepository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _scheduleRepository = scheduleRepository;
        _companyRepository = companyRepository;
    }

    public async Task<PaginatedResponse<CompanyScheduleResponse>> Handle(GetCompanyScheduleByCompanySlugQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо компанію за slug
        var company = await _companyRepository.GetBySlugAsync(request.Slug, cancellationToken);
        if (company == null)
            throw new InvalidOperationException($"Company with slug '{request.Slug}' not found.");

        // Створюємо фільтр для розкладу конкретної компанії
        Expression<Func<Domain.Entities.CompanySchedule, bool>> filter = s => s.CompanyId == company.Id;

        // Отримуємо пагіновані дані
        var pagedResult = await _scheduleRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "day",
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken);

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, $"companies/{request.Slug}/schedule");
    }
}
