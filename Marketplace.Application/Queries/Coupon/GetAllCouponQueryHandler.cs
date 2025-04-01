using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Presentation.Configs;
using MediatR;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Coupon;

public class GetAllCouponQueryHandler : IRequestHandler<GetAllCouponQuery, PaginatedResponse<CouponResponse>>
{
    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;
    private readonly FrontendConfig _frontendConfig;

    public GetAllCouponQueryHandler(
        ICouponRepository repository,
        IMapper mapper,
        IOptions<FrontendConfig> frontendConfig)
    {
        _repository = repository;
        _mapper = mapper;
        _frontendConfig = frontendConfig.Value;
    }

    public async Task<PaginatedResponse<CouponResponse>> Handle(GetAllCouponQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync();
        int total = totalCountQuery.Count();

        Expression<Func<Domain.Entities.Coupon, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Code.Contains(request.Filter) ||
                          a.Discount.ToString().Contains(request.Filter);
        }

        var addresses = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize
        );

        var mappedData = _mapper.Map<List<CouponResponse>>(addresses);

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
            $"{_frontendConfig.BaseUrl}/addresses?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<CouponResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_frontendConfig.BaseUrl}/addresses",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}