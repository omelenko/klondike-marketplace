﻿using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Services.UserRole;

public class UserRoleService : IUserRoleService
{
    private readonly IUserRepository _userRepository;

    public UserRoleService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task UpdateUserRoleBasedOnCompanyOwnershipAsync(Guid userId, bool isOwner, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            throw new KeyNotFoundException($"Користувача з ID {userId} не знайдено.");

        // Якщо користувач став власником компанії, змінюємо його роль на SellerOwner
        if (isOwner && user.Role == Role.Seller)
        {
            user.UpdateRole(Role.SellerOwner);
            await _userRepository.UpdateAsync(user, cancellationToken);
        }
        // Якщо користувач перестав бути власником компанії, змінюємо його роль на Seller
        else if (!isOwner && user.Role == Role.SellerOwner)
        {
            user.UpdateRole(Role.Seller);
            await _userRepository.UpdateAsync(user, cancellationToken);
        }
    }

    public async Task UpdateUserRoleBasedOnCompanyMembershipAsync(Guid userId, bool isMember, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            throw new KeyNotFoundException($"Користувача з ID {userId} не знайдено.");

        // Якщо користувач став членом компанії, змінюємо його роль на Seller
        if (isMember && user.Role == Role.Buyer)
        {
            user.UpdateRole(Role.Seller);
            await _userRepository.UpdateAsync(user, cancellationToken);
        }
        // Якщо користувач перестав бути членом компанії, змінюємо його роль на Buyer
        else if (!isMember && user.Role == Role.Seller)
        {
            user.UpdateRole(Role.Buyer);
            await _userRepository.UpdateAsync(user, cancellationToken);
        }
    }
}
