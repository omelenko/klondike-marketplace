﻿using Marketplace.Application.Services.UserRole;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class DeleteSellerCompanyUserCommandHandler : IRequestHandler<DeleteSellerCompanyUserCommand, bool>
{
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IUserRoleService _userRoleService;

    public DeleteSellerCompanyUserCommandHandler(
        ICompanyUserRepository companyUserRepository,
        IUserRoleService userRoleService)
    {
        _companyUserRepository = companyUserRepository;
        _userRoleService = userRoleService;
    }

    public async Task<bool> Handle(DeleteSellerCompanyUserCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок власника з компанією
        var ownerCompanyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.OwnerUserId && cu.IsOwner,
            cancellationToken: cancellationToken
        );

        var ownerCompanyUser = ownerCompanyUsers.FirstOrDefault();
        if (ownerCompanyUser == null)
            return false;

        // Перевіряємо, чи власник не намагається видалити сам себе
        if (request.OwnerUserId == request.UserIdToDelete)
            return false;

        // Отримуємо зв'язок користувача, якого видаляємо, з компанією
        var userCompanyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserIdToDelete && cu.CompanyId == ownerCompanyUser.CompanyId,
            cancellationToken: cancellationToken
        );

        var userCompanyUser = userCompanyUsers.FirstOrDefault();
        if (userCompanyUser == null)
            return false;

        // Зберігаємо значення IsOwner для подальшого використання
        bool wasOwner = userCompanyUser.IsOwner;

        // Видаляємо зв'язок користувача з компанією
        await _companyUserRepository.DeleteAsync(userCompanyUser.Id, cancellationToken);

        // Оновлюємо роль користувача
        if (wasOwner)
        {
            await _userRoleService.UpdateUserRoleBasedOnCompanyOwnershipAsync(
                request.UserIdToDelete,
                false,
                cancellationToken);
        }
        else
        {
            await _userRoleService.UpdateUserRoleBasedOnCompanyMembershipAsync(
                request.UserIdToDelete,
                false,
                cancellationToken);
        }

        return true;
    }
}
