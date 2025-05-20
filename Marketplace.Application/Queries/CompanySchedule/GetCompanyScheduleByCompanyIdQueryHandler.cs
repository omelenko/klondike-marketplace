﻿﻿using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanySchedule;

public class GetCompanyScheduleByCompanyIdQueryHandler :
    PaginatedQueryHandler<GetCompanyScheduleByCompanyIdQuery, Domain.Entities.CompanySchedule, CompanyScheduleResponse>,
    IRequestHandler<GetCompanyScheduleByCompanyIdQuery, PaginatedResponse<CompanyScheduleResponse>>
{
    private readonly ICompanyScheduleRepository _repository;

    public GetCompanyScheduleByCompanyIdQueryHandler(
        ICompanyScheduleRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CompanyScheduleResponse>> Handle(GetCompanyScheduleByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр для отримання розкладу конкретної компанії
        Expression<Func<Domain.Entities.CompanySchedule, bool>> filter = cs => cs.CompanyId == request.CompanyId;

        // Використовуємо новий метод для отримання пагінованих даних
        var pagedResult = await GetPagedDataAsync(
            _repository,
            filter,
            request,
            cancellationToken);

        // Створення пагінованої відповіді
        return CreatePaginatedResponse(request, pagedResult, $"api/companies/{request.CompanyId}/schedule");
    }
}
