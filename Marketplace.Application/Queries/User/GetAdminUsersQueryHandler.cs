﻿using System.Linq.Expressions;
using AutoMapper;
using Marketplace.Application.Extensions;
using Marketplace.Application.Queries.Common;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Marketplace.Application.Queries.User;

public class GetAdminUsersQueryHandler : IRequestHandler<GetAdminUsersQuery, PaginatedResponse<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetAdminUsersQueryHandler(
        IUserRepository userRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PaginatedResponse<UserDto>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken)
    {
        // Create filter for search and role
        Expression<Func<Domain.Entities.User, bool>>? filter = null;

        // Handle search parameter - use client evaluation for Value Objects
        if (!string.IsNullOrEmpty(request.Search))
        {
            var searchTerm = request.Search.ToLower();
            // First get all users, then filter on client side for Value Objects
            var allUsers = await _userRepository.GetAllAsync();
            var filteredUsers = allUsers.Where(u =>
                (u.Username != null && u.Username.ToLower().Contains(searchTerm)) ||
                (u.Email != null && u.Email.Value.ToLower().Contains(searchTerm))
            ).ToList();

            // Apply role filter if specified
            if (!string.IsNullOrEmpty(request.Role) && Enum.TryParse<Role>(request.Role, out var searchRoleEnum))
            {
                filteredUsers = filteredUsers.Where(u => u.Role == searchRoleEnum).ToList();
            }

            // Apply sorting
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                switch (request.OrderBy.ToLower())
                {
                    case "username":
                        filteredUsers = request.Descending
                            ? filteredUsers.OrderByDescending(u => u.Username).ToList()
                            : filteredUsers.OrderBy(u => u.Username).ToList();
                        break;
                    case "email":
                        filteredUsers = request.Descending
                            ? filteredUsers.OrderByDescending(u => u.Email?.Value).ToList()
                            : filteredUsers.OrderBy(u => u.Email?.Value).ToList();
                        break;
                    case "role":
                        filteredUsers = request.Descending
                            ? filteredUsers.OrderByDescending(u => u.Role).ToList()
                            : filteredUsers.OrderBy(u => u.Role).ToList();
                        break;
                    default:
                        filteredUsers = request.Descending
                            ? filteredUsers.OrderByDescending(u => u.Id).ToList()
                            : filteredUsers.OrderBy(u => u.Id).ToList();
                        break;
                }
            }

            // Apply pagination
            var totalCount = filteredUsers.Count;
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 15;
            var pagedUsers = filteredUsers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var searchUserDtos = _mapper.Map<List<UserDto>>(pagedUsers);

            return new PaginatedResponse<UserDto>
            {
                Data = searchUserDtos,
                Total = totalCount,
                PerPage = pageSize,
                CurrentPage = page,
                LastPage = (int)Math.Ceiling((double)totalCount / pageSize),
                From = totalCount == 0 ? 0 : ((page - 1) * pageSize) + 1,
                To = Math.Min(((page - 1) * pageSize) + pageSize, totalCount),
                Path = string.Empty
            };
        }

        // Handle role filter only (no search case)
        if (!string.IsNullOrEmpty(request.Role) && Enum.TryParse<Role>(request.Role, out var filterRoleEnum))
        {
            filter = u => u.Role == filterRoleEnum;
        }

        // Get paginated users (no search case)
        var users = await _userRepository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy ?? "Id",
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15
        );

        var pagedUserDtos = _mapper.Map<List<UserDto>>(users.Items);

        return new PaginatedResponse<UserDto>
        {
            Data = pagedUserDtos,
            Total = users.TotalCount,
            PerPage = users.PageSize,
            CurrentPage = users.Page,
            LastPage = users.TotalPages,
            From = users.TotalCount == 0 ? 0 : ((users.Page - 1) * users.PageSize) + 1,
            To = Math.Min(((users.Page - 1) * users.PageSize) + users.PageSize, users.TotalCount),
            Path = string.Empty
        };
    }
}
