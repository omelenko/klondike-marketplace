using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.ShippingMethod;

public class GetAllShippingMethodQueryHandler :
    PaginatedQueryHandler<GetAllShippingMethodQuery, Domain.Entities.ShippingMethod, ShippingMethodResponse>,
    IRequestHandler<GetAllShippingMethodQuery, PaginatedResponse<ShippingMethodResponse>>
{
    private readonly IShippingMethodRepository _repository;

    public GetAllShippingMethodQueryHandler(
        IShippingMethodRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<ShippingMethodResponse>> Handle(GetAllShippingMethodQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.ShippingMethod, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Price.Amount.ToString().Contains(request.Filter) ||
                    a.Name.ToString().Contains(request.Filter) ||
                    a.EstimatedDays.ToString().Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "shippingmethods");
    }
}
