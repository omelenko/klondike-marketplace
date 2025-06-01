using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.SellerRequest;

public class GetAllSellerRequestQueryHandler :
    PaginatedQueryHandler<GetAllSellerRequestQuery, Domain.Entities.SellerRequest, DetailedSellerRequestResponse>,
    IRequestHandler<GetAllSellerRequestQuery, PaginatedResponse<DetailedSellerRequestResponse>>
{
    private readonly ISellerRequestRepository _repository;

    public GetAllSellerRequestQueryHandler(
        ISellerRequestRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<DetailedSellerRequestResponse>> Handle(GetAllSellerRequestQuery request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"🔍 GetAllSellerRequestQueryHandler: Handling request with Filter='{request.Filter}', Status='{request.Status}', Page={request.Page}, PageSize={request.PageSize}");

        // Створюємо фільтр
        Expression<Func<Domain.Entities.SellerRequest, bool>>? filter = null;

        // Фільтр по статусу
        if (!string.IsNullOrEmpty(request.Status))
        {
            Console.WriteLine($"🔍 Applying status filter: {request.Status}");
            if (Enum.TryParse<Domain.Entities.RequestStatus>(request.Status, true, out var statusEnum))
            {
                filter = sr => sr.Status == statusEnum;
            }
        }

        // Текстовий фільтр
        if (!string.IsNullOrEmpty(request.Filter))
        {
            Console.WriteLine($"🔍 Applying text filter: {request.Filter}");
            var textFilter = (Expression<Func<Domain.Entities.SellerRequest, bool>>)(a =>
                a.AdditionalInformation.Contains(request.Filter) ||
                a.Company.Name.Contains(request.Filter) ||
                a.Company.Slug.Value.Contains(request.Filter) ||
                a.Company.Address.City.Contains(request.Filter) ||
                a.Company.Address.Region.Contains(request.Filter) ||
                a.Company.Address.Street.Contains(request.Filter) ||
                a.Company.Address.PostalCode.Contains(request.Filter) ||
                a.Company.ContactEmail.Value.Contains(request.Filter) ||
                a.Company.ContactPhone.Value.Contains(request.Filter) ||
                a.Company.Description.Contains(request.Filter) ||
                a.User.Username.Contains(request.Filter) ||
                a.User.Email.Value.Contains(request.Filter));

            // Комбінуємо фільтри
            if (filter != null)
            {
                filter = filter.And(textFilter);
            }
            else
            {
                filter = textFilter;
            }
        }

        if (filter == null)
        {
            Console.WriteLine("🔍 No filter applied - fetching all seller requests");
        }

        // Отримуємо пагіновані дані
        Console.WriteLine($"🔍 Calling repository with page={request.Page ?? 1}, pageSize={request.PageSize ?? 15}");
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: "CreatedAt", // Завжди сортуємо по даті створення
            descending: true, // Найновіші спочатку
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.SellerRequest, object>>[] {
                sr => sr.Company,
                sr => sr.User
            }
        );

        Console.WriteLine($"📊 Repository returned {pagedResult.Items?.Count() ?? 0} items out of {pagedResult.TotalCount} total");

        // Створюємо пагіновану відповідь
        var response = CreatePaginatedResponse(request, pagedResult, "sellerrequests");
        Console.WriteLine($"📤 Returning response with {response.Data?.Count() ?? 0} items");

        return response;
    }
}
