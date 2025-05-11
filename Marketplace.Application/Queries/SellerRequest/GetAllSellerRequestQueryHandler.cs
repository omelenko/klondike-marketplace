using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.SellerRequest;

public class GetAllSellerRequestQueryHandler : IRequestHandler<GetAllSellerRequestQuery, PaginatedResponse<SellerRequestResponse>>
{
    private readonly ISellerRequestRepository _repository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetAllSellerRequestQueryHandler(
        ISellerRequestRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<SellerRequestResponse>> Handle(GetAllSellerRequestQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync(cancellationToken: cancellationToken);
        int total = totalCountQuery.Count();

        Expression<Func<Domain.Entities.SellerRequest, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.AdditionalInformation.Contains(request.Filter) ||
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
                          a.User.Email.Value.Contains(request.Filter);
        }

        var productimages = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize,
            cancellationToken: cancellationToken
        );

        var mappedData = _mapper.Map<List<SellerRequestResponse>>(productimages);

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
            $"{_baseUrl}/productimages?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<SellerRequestResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/productimages",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}
