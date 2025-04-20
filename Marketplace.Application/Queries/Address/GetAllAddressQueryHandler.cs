using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Address;

public class GetAllAddressQueryHandler : IRequestHandler<GetAllAddressQuery, PaginatedResponse<AddressResponse>>
{
    private readonly IAddressRepository _repository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetAllAddressQueryHandler(
        IAddressRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<AddressResponse>> Handle(GetAllAddressQuery request, CancellationToken cancellationToken)
    {
        // Отримання загальної кількості записів
        var totalCountQuery = await _repository.GetAllAsync(); // Прибрано await, бо це IQueryable
        int total = totalCountQuery.Count(); // Додано асинхронність

        // Побудова фільтра
        Expression<Func<Domain.Entities.Address, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.AddressVO.Region.Contains(request.Filter) ||
                         a.AddressVO.City.Contains(request.Filter) ||
                         a.AddressVO.Street.Contains(request.Filter) ||
                         a.AddressVO.PostalCode.Contains(request.Filter);
        }

        // Отримання пагінованих даних
        var addresses = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page, // Залишаємо nullable, метод GetAllAsync підтримує це
            pageSize: request.PageSize // Залишаємо nullable
        );

        var mappedData = _mapper.Map<List<AddressResponse>>(addresses);

        // Обчислення метаданих пагінації
        int page = request.Page ?? 1; // Використовуємо значення за замовчуванням, якщо null
        int pageSize = request.PageSize ?? 15; // Використовуємо значення за замовчуванням, якщо null
        int lastPage = (int)Math.Ceiling(total / (double)pageSize); // Приводимо до double для коректного ділення
        int from = ((page - 1) * pageSize) + 1; // Використовуємо локальні не-null змінні
        int to = Math.Min(from + pageSize - 1, total); // Без проблем із типами

        // Формування URL-адрес
        var queryParams = new Dictionary<string, string?>
        {
            { "filter", request.Filter },
            { "orderBy", request.OrderBy },
            { "descending", request.Descending.ToString().ToLower() },
            { "pageSize", pageSize.ToString() } // Використовуємо локальну змінну
        };

        string BuildUrl(int pageNum) =>
            $"{_baseUrl}/addresses?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<AddressResponse>
        {
            Total = total,
            PerPage = pageSize, // Використовуємо локальну змінну
            CurrentPage = page, // Використовуємо локальну змінну
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/addresses",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}