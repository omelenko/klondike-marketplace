using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Product;

public class GetAllProductQueryHandler :
    PaginatedQueryHandler<GetAllProductQuery, Domain.Entities.Product, ProductResponse>,
    IRequestHandler<GetAllProductQuery, PaginatedResponse<ProductResponse>>
{
    private readonly IProductRepository _repository;

    public GetAllProductQueryHandler(
        IProductRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ProductResponse>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Product, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Slug.Value.Contains(request.Filter) ||
                    a.Name.Contains(request.Filter) ||
                    a.Status.ToString().Contains(request.Filter) ||
                    //a.Attributes
                    a.Description.Contains(request.Filter) ||
                    a.Company.Name.Contains(request.Filter) ||
                    a.Company.Slug.Value.Contains(request.Filter) ||
                    a.Company.Address.City.Contains(request.Filter) ||
                    a.Company.Address.Region.Contains(request.Filter) ||
                    a.Company.Address.Street.Contains(request.Filter) ||
                    a.Company.Address.PostalCode.Contains(request.Filter) ||
                    a.Company.ContactEmail.Value.Contains(request.Filter) ||
                    a.Company.ContactPhone.Value.Contains(request.Filter) ||
                    a.Company.Description.Contains(request.Filter) ||
                    a.Category.Name.Contains(request.Filter) ||
                    a.Category.Slug.Value.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Product, object>>[] {
                p => p.Company,
                p => p.Category
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "products");
    }
}
