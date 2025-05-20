﻿using Marketplace.Application.Services.UserRole;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.CompanyUser;

public class AddSellerCompanyUserCommandHandler : IRequestHandler<AddSellerCompanyUserCommand, Guid>
{
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleService _userRoleService;

    public AddSellerCompanyUserCommandHandler(
        ICompanyUserRepository companyUserRepository,
        IUserRepository userRepository,
        IUserRoleService userRoleService)
    {
        _companyUserRepository = companyUserRepository;
        _userRepository = userRepository;
        _userRoleService = userRoleService;
    }

    public async Task<Guid> Handle(AddSellerCompanyUserCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок власника з компанією
        var ownerCompanyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.OwnerUserId && cu.IsOwner,
            cancellationToken: cancellationToken
        );
        
        var ownerCompanyUser = ownerCompanyUsers.FirstOrDefault();
        if (ownerCompanyUser == null)
            throw new UnauthorizedAccessException("Ви не є власником жодної компанії.");

        // Перевіряємо, чи існує користувач, якого додаємо
        var userToAdd = await _userRepository.GetByIdAsync(request.UserIdToAdd, cancellationToken);
        if (userToAdd == null)
            throw new InvalidOperationException($"Користувача з ID {request.UserIdToAdd} не знайдено.");

        // Перевіряємо, чи користувач вже не є членом компанії
        var existingCompanyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserIdToAdd && cu.CompanyId == ownerCompanyUser.CompanyId,
            cancellationToken: cancellationToken
        );

        if (existingCompanyUsers.Any())
            throw new InvalidOperationException("Цей користувач вже є членом компанії.");

        // Створюємо новий зв'язок користувача з компанією
        var companyUser = new Domain.Entities.CompanyUser(
            ownerCompanyUser.CompanyId,
            request.UserIdToAdd,
            request.IsOwner
        );

        await _companyUserRepository.AddAsync(companyUser, cancellationToken);

        // Якщо користувач є власником компанії, оновлюємо його роль
        if (request.IsOwner)
        {
            await _userRoleService.UpdateUserRoleBasedOnCompanyOwnershipAsync(
                request.UserIdToAdd,
                true,
                cancellationToken);
        }
        else
        {
            await _userRoleService.UpdateUserRoleBasedOnCompanyMembershipAsync(
                request.UserIdToAdd,
                true,
                cancellationToken);
        }

        return companyUser.Id;
    }
}
