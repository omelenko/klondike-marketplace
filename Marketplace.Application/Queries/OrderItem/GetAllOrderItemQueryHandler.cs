using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Application.Configs;
using MediatR;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.OrderItem;

public class GetAllOrderItemQueryHandler : IRequestHandler<GetAllOrderItemQuery, PaginatedResponse<OrderItemResponse>>
{
    private readonly IOrderItemRepository _repository;
    private readonly IMapper _mapper;
    private readonly FrontendConfig _frontendConfig;

    public GetAllOrderItemQueryHandler(
        IOrderItemRepository repository,
        IMapper mapper,
        IOptions<FrontendConfig> frontendConfig)
    {
        _repository = repository;
        _mapper = mapper;
        _frontendConfig = frontendConfig.Value;
    }

    public async Task<PaginatedResponse<OrderItemResponse>> Handle(GetAllOrderItemQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync();
        int total = totalCountQuery.Count();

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

        var orderitems = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize
        );

        var mappedData = _mapper.Map<List<OrderItemResponse>>(orderitems);

        int page = request.Page ?? 1;
        int pageSize = request.PageSize ?? 15;
        int lastPage = (int)Math.Ceiling(total / (double)pageSize);
        int from = ((page - 1) * pageSize) + 1;
        int to = Math.Min(from + pageSize - 1, total);

        var queryParams = new Dictionary<string, string?>
        {
            { "filter", request.Filter },
            { "orderBy", request.OrderBy },
            { "descending", request.Descending.ToString().ToLower() },
            { "pageSize", pageSize.ToString() }
        };

        string BuildUrl(int pageNum) =>
            $"{_frontendConfig.BaseUrl}/orderitems?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<OrderItemResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_frontendConfig.BaseUrl}/orderitems",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}