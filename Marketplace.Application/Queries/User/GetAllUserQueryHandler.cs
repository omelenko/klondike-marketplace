using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.User;

public class GetAllUserQueryHandler : IRequestHandler<GetAllUserQuery, PaginatedResponse<UserResponse>>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly string _baseUrl;

    public GetAllUserQueryHandler(
        IUserRepository repository,
        IConfiguration configuration,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
        _baseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    public async Task<PaginatedResponse<UserResponse>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
    {
        // Get all users first without filtering
        var allUsers = await _repository.GetAllAsync(
            filter: null, // No filter initially
            orderBy: request.OrderBy,
            descending: request.Descending,
            cancellationToken: cancellationToken
        );

        // Apply filtering in memory
        var filteredUsers = allUsers;
        if (!string.IsNullOrEmpty(request.Filter))
        {
            string filter = request.Filter.ToLower();
            filteredUsers = allUsers.Where(u =>
                (u.UserName != null && u.UserName.ToLower().Contains(filter)) ||
                (u.Email != null && u.Email.Value.ToLower().Contains(filter))
            ).ToList();
        }

        // Apply pagination in memory
        int total = filteredUsers.Count();
        int page = request.Page ?? 1;
        int pageSize = request.PageSize ?? 15;

        var pagedUsers = filteredUsers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var mappedData = _mapper.Map<List<UserResponse>>(pagedUsers);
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
            $"{_baseUrl}/users?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}&page={pageNum}";

        return new PaginatedResponse<UserResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{_baseUrl}/users",
            From = from,
            To = to,
            Data = mappedData
        };
    }
}
