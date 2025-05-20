using System.Linq.Expressions;
using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Queries.User;

public class GetAllUserQueryHandler :
    PaginatedQueryHandler<GetAllUserQuery, Domain.Entities.User, UserResponse>,
    IRequestHandler<GetAllUserQuery, PaginatedResponse<UserResponse>>
{
    private readonly IUserRepository _repository;

    public GetAllUserQueryHandler(
        IUserRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<UserResponse>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
    {
        // Створюємо фільтр
        Expression<Func<Domain.Entities.User, bool>>? filter = null;

        if (!string.IsNullOrEmpty(request.Filter))
        {
            filter = a => a.Username!.Contains(request.Filter) ||
                    a.Email.Value.Contains(request.Filter) ||
                    a.Birthday.ToString()!.Contains(request.Filter);
        }

        // Отримуємо пагіновані дані
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Створюємо пагіновану відповідь
        return CreatePaginatedResponse(request, pagedResult, "users");
    }
}
