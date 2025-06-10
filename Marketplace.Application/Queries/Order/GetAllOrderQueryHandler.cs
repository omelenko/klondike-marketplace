using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Order;

public class GetAllOrderQueryHandler :
    PaginatedQueryHandler<GetAllOrderQuery, Domain.Entities.Order, OrderResponse>,
    IRequestHandler<GetAllOrderQuery, PaginatedResponse<OrderResponse>>
{
    private readonly IOrderRepository _repository;

    public GetAllOrderQueryHandler(
        IOrderRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<OrderResponse>> Handle(GetAllOrderQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Order, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            // Оптимізований фільтр - уникаємо Contains() на числових полях
            filter = a => a.Status.ToString().Contains(request.Filter);
        }

        // Отримуємо пагіновані дані з Customer для відображення імені та email
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "CreatedAt", // За замовчуванням сортуємо за датою
            descending: request.OrderBy == null ? true : request.Descending, // Найновіші спочатку
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 10, // Зменшуємо розмір сторінки для швидкості
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Order, object>>[] {
                o => o.Customer // Тільки Customer для імені та email
            }
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "orders");
    }
}
