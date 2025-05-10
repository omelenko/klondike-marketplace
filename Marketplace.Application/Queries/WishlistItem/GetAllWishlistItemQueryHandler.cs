using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.WishlistItem;

public class GetAllWishlistItemQueryHandler : IRequestHandler<GetAllWishlistItemQuery, PaginatedResponse<WishlistItemResponse>>
{
    private readonly IWishlistItemRepository _repository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetAllWishlistItemQueryHandler(
        IWishlistItemRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<WishlistItemResponse>> Handle(GetAllWishlistItemQuery request, CancellationToken cancellationToken)
    {
        var totalCountQuery = await _repository.GetAllAsync(cancellationToken: cancellationToken);
        int total = totalCountQuery.Count();

        Expression<Func<Domain.Entities.WishlistItem, bool>>? filter = null;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Wishlist.Name.Contains(request.Filter) ||
                          a.Wishlist.User.UserName!.Contains(request.Filter) ||
                          a.Wishlist.User.Email.Value.Contains(request.Filter) ||
                          a.Wishlist.User.Birthday.ToString()!.Contains(request.Filter) ||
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

        var wishlistitems = await _repository.GetAllAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page,
            pageSize: request.PageSize,
            cancellationToken: cancellationToken);

        var mappedData = _mapper.Map<List<WishlistItemResponse>>(wishlistitems);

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
            $"{_baseUrl}/wishlistitems?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<WishlistItemResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/wishlistitems",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}