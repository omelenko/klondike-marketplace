﻿using System.Linq.Expressions;
using AutoMapper;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Queries.User;

public class GetAdminUsersQueryHandler :
    PaginatedQueryHandler<GetAdminUsersQuery, Domain.Entities.User, UserResponse>,
    IRequestHandler<GetAdminUsersQuery, PaginatedResponse<UserResponse>>
{
    private readonly IUserRepository _repository;

    public GetAdminUsersQueryHandler(
        IUserRepository repository,
        IConfiguration configuration,
        IMapper mapper) : base(configuration, mapper)
    {
        _repository = repository;
    }

    public async Task<PaginatedResponse<UserResponse>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken)
    {
        // Create filter for search and role
        Expression<Func<Domain.Entities.User, bool>>? filter = null;

        // Handle search parameter
        if (!string.IsNullOrEmpty(request.Search))
        {
            var searchTerm = request.Search.ToLower();
            filter = u =>
                (u.Username != null && u.Username.ToLower().Contains(searchTerm)) ||
                (u.Email.Value != null && u.Email.Value.ToLower().Contains(searchTerm));
        }

        // Handle role filter
        if (!string.IsNullOrEmpty(request.Role))
        {
            // Try to parse the role string to the Role enum
            if (Enum.TryParse<Role>(request.Role, true, out var roleEnum))
            {
                // Combine with existing filter if there is one
                if (filter != null)
                {
                    var existingFilter = filter;
                    filter = u => existingFilter.Compile()(u) && u.Role == roleEnum;
                }
                else
                {
                    filter = u => u.Role == roleEnum;
                }
            }
        }



        // Get paginated data
        var pagedResult = await _repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken
        );

        // Create paginated response
        return CreatePaginatedResponse(request, pagedResult, "api/admin/users");
    }
}
