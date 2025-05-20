﻿using Marketplace.Domain.Entities;

namespace Marketplace.Application.Services.UserRole;

public interface IUserRoleService
{
    Task UpdateUserRoleBasedOnCompanyOwnershipAsync(Guid userId, bool isOwner, CancellationToken cancellationToken);
    Task UpdateUserRoleBasedOnCompanyMembershipAsync(Guid userId, bool isMember, CancellationToken cancellationToken);
}
