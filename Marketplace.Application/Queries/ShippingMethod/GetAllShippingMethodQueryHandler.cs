using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Application.Configs;
using MediatR;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.ShippingMethod;

public class GetAllShippingMethodQueryHandler : IRequestHandler<GetAllShippingMethodQuery, PaginatedResponse<ShippingMethodResponse>>
{
    private readonly IShippingMethodRepository _repository;
    private readonly IMapper _mapper;
    private readonly FrontendConfig _frontendConfig;

    public GetAllShippingMethodQueryHandler(
        IShippingMethodRepository repository,
        IMapper mapper,
        IOptions<FrontendConfig> frontendConfig)
    {
        _repository = repository;
        _mapper = mapper;
        _frontendConfig = frontendConfig.Value;
    }

    public async Task<PaginatedResponse<ShippingMethodResponse>> Handle(GetAllShippingMethodQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync();
        int total = totalCountQuery.Count();

        Expression<Func<Domain.Entities.ShippingMethod, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Price.Amount.ToString().Contains(request.Filter) ||
                          a.Name.ToString().Contains(request.Filter) ||
                          a.EstimatedDays.ToString().Contains(request.Filter);
        }

        var shippingmethods = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize
        );

        var mappedData = _mapper.Map<List<ShippingMethodResponse>>(shippingmethods);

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
            $"{_frontendConfig.BaseUrl}/shippingmethods?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<ShippingMethodResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_frontendConfig.BaseUrl}/shippingmethods",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}