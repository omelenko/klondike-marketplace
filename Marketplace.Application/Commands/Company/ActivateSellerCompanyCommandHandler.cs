﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class ActivateSellerCompanyCommandHandler : IRequestHandler<ActivateSellerCompanyCommand, bool>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public ActivateSellerCompanyCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(ActivateSellerCompanyCommand request, CancellationToken cancellationToken)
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

        // Активуємо компанію (встановлюємо статус схвалення)
        company.IsApproved = true;
        company.ApprovedAt = DateTime.UtcNow;
        company.ApprovedByUserId = request.UserId;

        await _companyRepository.UpdateAsync(company, cancellationToken);
        return true;
    }
}
