﻿using Marketplace.Application.Services.UserRole;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class UpdateSellerCompanyUserCommandHandler : IRequestHandler<UpdateSellerCompanyUserCommand, bool>
{
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IUserRoleService _userRoleService;

    public UpdateSellerCompanyUserCommandHandler(
        ICompanyUserRepository companyUserRepository,
        IUserRoleService userRoleService)
    {
        _companyUserRepository = companyUserRepository;
        _userRoleService = userRoleService;
    }

    public async Task<bool> Handle(UpdateSellerCompanyUserCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок власника з компанією
        var ownerCompanyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.OwnerUserId && cu.IsOwner,
            cancellationToken: cancellationToken
        );
        
        var ownerCompanyUser = ownerCompanyUsers.FirstOrDefault();
        if (ownerCompanyUser == null)
            return false;

        // Отримуємо зв'язок користувача, якого оновлюємо, з компанією
        var userCompanyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserIdToUpdate && cu.CompanyId == ownerCompanyUser.CompanyId,
            cancellationToken: cancellationToken
        );

        var userCompanyUser = userCompanyUsers.FirstOrDefault();
        if (userCompanyUser == null)
            return false;

        // Зберігаємо попереднє значення IsOwner для порівняння
        bool wasOwner = userCompanyUser.IsOwner;

        // Оновлюємо статус власника
        userCompanyUser.IsOwner = request.IsOwner;
        await _companyUserRepository.UpdateAsync(userCompanyUser, cancellationToken);

        // Якщо статус власника змінився, оновлюємо роль користувача
        if (wasOwner != request.IsOwner)
        {
            if (request.IsOwner)
            {
                await _userRoleService.UpdateUserRoleBasedOnCompanyOwnershipAsync(
                    request.UserIdToUpdate,
                    true,
                    cancellationToken);
            }
            else
            {
                await _userRoleService.UpdateUserRoleBasedOnCompanyOwnershipAsync(
                    request.UserIdToUpdate,
                    false,
                    cancellationToken);
            }
        }

        return true;
    }
}
