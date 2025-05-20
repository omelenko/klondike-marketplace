﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class DeactivateSellerCompanyCommandHandler : IRequestHandler<DeactivateSellerCompanyCommand, bool>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public DeactivateSellerCompanyCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(DeactivateSellerCompanyCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return false;

        // Перевіряємо, чи користувач є власником компанії
        if (!companyUser.IsOwner)
            return false;

        // Отримуємо компанію
        var company = await _companyRepository.GetByIdAsync(companyUser.CompanyId, cancellationToken);
        if (company == null)
            return false;

        // Деактивуємо компанію (скидаємо статус схвалення)
        company.IsApproved = false;
        company.ApprovedAt = null;
        company.ApprovedByUserId = null;

        await _companyRepository.UpdateAsync(company, cancellationToken);
        return true;
    }
}
