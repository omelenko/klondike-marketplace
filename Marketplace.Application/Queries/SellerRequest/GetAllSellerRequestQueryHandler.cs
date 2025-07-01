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

        // Текстовий фільтр - використовуємо клієнтську оцінку для Value Objects
        if (!string.IsNullOrEmpty(request.Filter))
        {
            Console.WriteLine($"🔍 Applying text filter: '{request.Filter}'");

            // Отримуємо всі записи з базовим фільтром (без пагінації)
            var allItems = await _repository.GetAllAsync(
                filter: filter,
                orderBy: "CreatedAt",
                descending: true,
                page: null,
                pageSize: null,
                cancellationToken: cancellationToken,
                includes: new Expression<Func<Domain.Entities.SellerRequest, object>>[] {
                    sr => sr.User
                }
            );

            Console.WriteLine($"📊 Retrieved {allItems.Count()} items from database");

            // Застосовуємо текстовий фільтр на клієнті
            var searchTerm = request.Filter.ToLower();
            var filteredItems = allItems.Where(sr =>
                (sr.AdditionalInformation != null && sr.AdditionalInformation.ToLower().Contains(searchTerm)) ||
                (sr.User?.Username != null && sr.User.Username.ToLower().Contains(searchTerm)) ||
                (sr.User?.Email?.Value != null && sr.User.Email.Value.ToLower().Contains(searchTerm))
            ).ToList();

            Console.WriteLine($"📊 After client-side filtering: {filteredItems.Count} items");

            // Застосовуємо пагінацію до відфільтрованих результатів
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 15;
            var totalCount = filteredItems.Count;
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var paginatedItems = filteredItems
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Створюємо пагіновану відповідь з відфільтрованими даними
            var filteredPagedResult = new PagedResult<Domain.Entities.SellerRequest>
            {
                Items = paginatedItems,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };

            var response = CreatePaginatedResponse(request, filteredPagedResult, "sellerrequests");
            Console.WriteLine($"📤 Returning filtered response with {response.Data?.Count() ?? 0} items out of {totalCount} total");

            return response;
        }

        // Якщо немає текстового фільтру, використовуємо стандартну логіку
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
                sr => sr.User
            }
        );

        Console.WriteLine($"📊 Repository returned {pagedResult.Items?.Count() ?? 0} items out of {pagedResult.TotalCount} total");

        // Створюємо пагіновану відповідь
        var standardResponse = CreatePaginatedResponse(request, pagedResult, "sellerrequests");
        Console.WriteLine($"📤 Returning standard response with {standardResponse.Data?.Count() ?? 0} items");

        return standardResponse;
    }
}
