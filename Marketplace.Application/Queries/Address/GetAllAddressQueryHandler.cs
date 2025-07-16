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

        // Створюємо список умов фільтрації
        var filterConditions = new List<Expression<Func<Domain.Entities.Address, bool>>>();

        // Загальний текстовий фільтр (нечутливий до регістру)
        if (!string.IsNullOrEmpty(request.Filter))
        {
            var filterLower = request.Filter.ToLower();
            filterConditions.Add(a =>
                a.AddressVO.Region.ToLower().Contains(filterLower) ||
                a.AddressVO.City.ToLower().Contains(filterLower) ||
                a.AddressVO.Street.ToLower().Contains(filterLower) ||
                a.AddressVO.PostalCode.ToLower().Contains(filterLower));
        }

        // Фільтр по користувачу (ID)
        if (request.UserId.HasValue)
        {
            filterConditions.Add(a => a.UserId == request.UserId.Value);
        }

        // Фільтр по користувачу (Email) - використовуємо прямий доступ до User.Email
        if (!string.IsNullOrEmpty(request.UserEmail))
        {
            var emailLower = request.UserEmail.ToLower();
            filterConditions.Add(a => a.User != null && a.User.Email.Value.ToLower().Contains(emailLower));
        }

        // Фільтр по регіону
        if (!string.IsNullOrEmpty(request.Region))
        {
            var regionLower = request.Region.ToLower();
            filterConditions.Add(a => a.AddressVO.Region.ToLower().Contains(regionLower));
        }

        // Фільтр по місту
        if (!string.IsNullOrEmpty(request.City))
        {
            var cityLower = request.City.ToLower();
            filterConditions.Add(a => a.AddressVO.City.ToLower().Contains(cityLower));
        }

        // Фільтр по поштовому коду
        if (!string.IsNullOrEmpty(request.PostalCode))
        {
            var postalCodeLower = request.PostalCode.ToLower();
            filterConditions.Add(a => a.AddressVO.PostalCode.ToLower().Contains(postalCodeLower));
        }

        // Об'єднуємо всі умови через AND
        if (filterConditions.Any())
        {
            filter = filterConditions.Aggregate((expr1, expr2) =>
                Expression.Lambda<Func<Domain.Entities.Address, bool>>(
                    Expression.AndAlso(expr1.Body, expr2.Body),
                    expr1.Parameters));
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
