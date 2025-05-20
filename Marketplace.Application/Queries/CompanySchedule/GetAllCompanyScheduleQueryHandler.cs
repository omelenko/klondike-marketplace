using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanySchedule;

public class GetAllCompanyScheduleQueryHandler :
    PaginatedQueryHandler<GetAllCompanyScheduleQuery, Domain.Entities.CompanySchedule, CompanyScheduleResponse>,
    IRequestHandler<GetAllCompanyScheduleQuery, PaginatedResponse<CompanyScheduleResponse>>
{
    private readonly ICompanyScheduleRepository _repository;

    public GetAllCompanyScheduleQueryHandler(
        ICompanyScheduleRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CompanyScheduleResponse>> Handle(GetAllCompanyScheduleQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.CompanySchedule, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Company.Name.Contains(request.Filter) ||
                    a.Day.ToString().Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: cs => cs.Company
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "companyschedules");
    }
}
