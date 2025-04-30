using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Rating;

public class GetAllRatingQueryHandler : IRequestHandler<GetAllRatingQuery, PaginatedResponse<RatingResponse>>
{
    private readonly IRatingRepository _repository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetAllRatingQueryHandler(
        IRatingRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<RatingResponse>> Handle(GetAllRatingQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync(cancellationToken: cancellationToken);
        int total = totalCountQuery.Count();

        Expression<Func<Domain.Entities.Rating, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Product.Slug.Value.Contains(request.Filter) ||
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
                          a.Product.Category.Slug.Value.Contains(request.Filter) ||
                          a.Accuracy.ToString().Contains(request.Filter) ||
                          a.DeliveryTime.ToString().Contains(request.Filter) ||
                          a.Service.ToString().Contains(request.Filter) ||
                          a.Comment!.Contains(request.Filter);
        }

        var ratings = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize,
            cancellationToken: cancellationToken
        );

        var mappedData = _mapper.Map<List<RatingResponse>>(ratings);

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
            $"{_baseUrl}/ratings?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<RatingResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/ratings",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}
