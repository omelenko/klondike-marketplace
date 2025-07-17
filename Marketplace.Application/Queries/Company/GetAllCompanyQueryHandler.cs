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

        // Створюємо комбінований фільтр (нечутливий до регістру)
        var filterLower = request.Filter?.ToLower();

        if (!string.IsNullOrEmpty(request.Filter) && request.IsApproved.HasValue && request.IsFeatured.HasValue)
        {
            // Всі три фільтри
            filter = a => (a.Name.ToLower().Contains(filterLower!) || a.Description.ToLower().Contains(filterLower!))
                         && (request.IsApproved.Value ? a.ApprovedAt != null : a.ApprovedAt == null)
                         && a.IsFeatured == request.IsFeatured.Value;
        }
        else if (!string.IsNullOrEmpty(request.Filter) && request.IsApproved.HasValue)
        {
            // Текстовий пошук + статус
            filter = a => (a.Name.ToLower().Contains(filterLower!) || a.Description.ToLower().Contains(filterLower!))
                         && (request.IsApproved.Value ? a.ApprovedAt != null : a.ApprovedAt == null);
        }
        else if (!string.IsNullOrEmpty(request.Filter) && request.IsFeatured.HasValue)
        {
            // Текстовий пошук + featured
            filter = a => (a.Name.ToLower().Contains(filterLower!) || a.Description.ToLower().Contains(filterLower!))
                         && a.IsFeatured == request.IsFeatured.Value;
        }
        else if (request.IsApproved.HasValue && request.IsFeatured.HasValue)
        {
            // Статус + featured
            filter = a => (request.IsApproved.Value ? a.ApprovedAt != null : a.ApprovedAt == null) && a.IsFeatured == request.IsFeatured.Value;
        }
        else if (!string.IsNullOrEmpty(request.Filter))
        {
            // Тільки текстовий пошук
            filter = a => a.Name.ToLower().Contains(filterLower!) || a.Description.ToLower().Contains(filterLower!);
        }
        else if (request.IsApproved.HasValue)
        {
            // Тільки фільтр по статусу
            filter = a => (request.IsApproved.Value ? a.ApprovedAt != null : a.ApprovedAt == null);
        }
        else if (request.IsFeatured.HasValue)
        {
            // Тільки фільтр по featured
            filter = a => a.IsFeatured == request.IsFeatured.Value;
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "ApprovedAt", // За замовчуванням сортуємо по даті затвердження
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "companies");
    }
}
