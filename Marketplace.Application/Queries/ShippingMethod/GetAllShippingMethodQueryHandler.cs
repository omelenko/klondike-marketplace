using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.ShippingMethod;

public class GetAllShippingMethodQueryHandler : IRequestHandler<GetAllShippingMethodQuery, PaginatedResponse<ShippingMethodResponse>>
{
    private readonly IShippingMethodRepository _repository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetAllShippingMethodQueryHandler(
        IShippingMethodRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<ShippingMethodResponse>> Handle(GetAllShippingMethodQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync(cancellationToken: cancellationToken);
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
            pageSize: request.PageSize,
            cancellationToken: cancellationToken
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
            $"{_baseUrl}/shippingmethods?{string.Join("&", queryParams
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
            Path = $"{_baseUrl}/shippingmethods",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}
