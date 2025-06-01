using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Company;

public class GetAllCompanyQueryHandler :
    PaginatedQueryHandler<GetAllCompanyQuery, Domain.Entities.Company, CompanyResponse>,
    IRequestHandler<GetAllCompanyQuery, PaginatedResponse<CompanyResponse>>
{
    private readonly ICompanyRepository _repository;

    public GetAllCompanyQueryHandler(
        ICompanyRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CompanyResponse>> Handle(GetAllCompanyQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Company, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Name.Contains(request.Filter) ||
                    a.Slug.Value.Contains(request.Filter) ||
                    a.Address.City.Contains(request.Filter) ||
                    a.Address.Region.Contains(request.Filter) ||
                    a.Address.Street.Contains(request.Filter) ||
                    a.Address.PostalCode.Contains(request.Filter) ||
                    a.ContactEmail.Value.Contains(request.Filter) ||
                    a.ContactPhone.Value.Contains(request.Filter) ||
                    a.Description.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "Name", // За замовчуванням сортуємо по імені
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "companies");
    }
}
