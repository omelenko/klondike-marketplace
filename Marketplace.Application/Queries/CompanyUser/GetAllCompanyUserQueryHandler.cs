using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.CompanyUser;

public class GetAllCompanyUserQueryHandler :
    PaginatedQueryHandler<GetAllCompanyUserQuery, Domain.Entities.CompanyUser, CompanyUserResponse>,
    IRequestHandler<GetAllCompanyUserQuery, PaginatedResponse<CompanyUserResponse>>
{
    private readonly ICompanyUserRepository _repository;

    public GetAllCompanyUserQueryHandler(
        ICompanyUserRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<CompanyUserResponse>> Handle(GetAllCompanyUserQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.CompanyUser, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Company.Name.Contains(request.Filter) ||
                    a.Company.Slug.Value.Contains(request.Filter) ||
                    a.Company.Address.City.Contains(request.Filter) ||
                    a.Company.Address.Region.Contains(request.Filter) ||
                    a.Company.Address.Street.Contains(request.Filter) ||
                    a.Company.Address.PostalCode.Contains(request.Filter) ||
                    a.Company.ContactEmail.Value.Contains(request.Filter) ||
                    a.Company.ContactPhone.Value.Contains(request.Filter) ||
                    a.Company.Description.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.CompanyUser, object>>[] {
                cu => cu.Company,
                cu => cu.User
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "companyusers");
    }
}