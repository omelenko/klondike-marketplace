using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.OrderItem;

public class GetAllOrderItemQueryHandler :
    PaginatedQueryHandler<GetAllOrderItemQuery, Domain.Entities.OrderItem, OrderItemResponse>,
    IRequestHandler<GetAllOrderItemQuery, PaginatedResponse<OrderItemResponse>>
{
    private readonly IOrderItemRepository _repository;

    public GetAllOrderItemQueryHandler(
        IOrderItemRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<OrderItemResponse>> Handle(GetAllOrderItemQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.OrderItem, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Order.Status.ToString().Contains(request.Filter) ||
                    a.Order.TotalPrice.Amount.ToString().Contains(request.Filter) ||
                    a.Product.Slug.Value.Contains(request.Filter) ||
                    a.Product.Name.Contains(request.Filter) ||
                    a.Product.Status.ToString().Contains(request.Filter) ||
                    //a.Attributes
                    a.Product.Description.Contains(request.Filter) ||
                    a.Product.Company.Name.Contains(request.Filter) ||
                    a.Product.Company.Slug.Value.Contains(request.Filter) ||
                    a.Product.Company.Address.City.Contains(request.Filter) ||
                    a.Product.Company.Address.Region.Contains(request.Filter) ||
                    a.Product.Company.Address.Street.Contains(request.Filter) ||
                    a.Product.Company.Address.PostalCode.Contains(request.Filter) ||
                    a.Product.Company.ContactEmail.Value.Contains(request.Filter) ||
                    a.Product.Company.ContactPhone.Value.Contains(request.Filter) ||
                    a.Product.Company.Description.Contains(request.Filter) ||
                    a.Product.Category.Name.Contains(request.Filter) ||
                    a.Product.Category.Slug.Value.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.OrderItem, object>>[] {
                oi => oi.Order,
                oi => oi.Product,
                oi => oi.Product.Company,
                oi => oi.Product.Category
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "orderitems");
    }
}
