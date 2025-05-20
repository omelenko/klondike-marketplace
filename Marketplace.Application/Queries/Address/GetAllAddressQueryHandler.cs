using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Address;

public class GetAllAddressQueryHandler :
    PaginatedQueryHandler<GetAllAddressQuery, Domain.Entities.Address, AddressResponse>,
    IRequestHandler<GetAllAddressQuery, PaginatedResponse<AddressResponse>>
{
    private readonly IAddressRepository _repository;

    public GetAllAddressQueryHandler(
        IAddressRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<AddressResponse>> Handle(GetAllAddressQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.Address, bool>>? filter = null;

        // Спочатку перевіряємо, чи є фільтр за користувачем
        if (request.UserId.HasValue)
        {
            // Якщо є також текстовий фільтр, комбінуємо обидва фільтри
            if (!string.IsNullOrEmpty(request.Filter))
            {
                var userId = request.UserId.Value; // Зберігаємо значення для використання в замиканні
                filter = a => a.UserId == userId &&
                           (a.AddressVO.Region.Contains(request.Filter) ||
                            a.AddressVO.City.Contains(request.Filter) ||
                            a.AddressVO.Street.Contains(request.Filter) ||
                            a.AddressVO.PostalCode.Contains(request.Filter));
            }
            else
            {
                filter = a => a.UserId == request.UserId.Value;
            }
        }
        // Якщо немає фільтра за користувачем, але є текстовий фільтр
        else if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.AddressVO.Region.Contains(request.Filter) ||
                       a.AddressVO.City.Contains(request.Filter) ||
                       a.AddressVO.Street.Contains(request.Filter) ||
                       a.AddressVO.PostalCode.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: a => a.User
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "addresses");
    }
}
