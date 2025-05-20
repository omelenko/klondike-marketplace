﻿using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class UpdateSellerCompanySettingsCommandHandler : IRequestHandler<UpdateSellerCompanySettingsCommand, bool>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public UpdateSellerCompanySettingsCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(UpdateSellerCompanySettingsCommand request, CancellationToken cancellationToken)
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

        // Оновлюємо налаштування компанії
        company.Update(
            contactEmail: new Email(request.ContactEmail),
            contactPhone: new Phone(request.ContactPhone),
            addressRegion: request.AddressRegion,
            addressStreet: request.AddressStreet,
            addressCity: request.AddressCity,
            addressPostalCode: request.AddressPostalCode,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            metaImage: !string.IsNullOrEmpty(request.MetaImage) ? new Url(request.MetaImage) : null
        );

        await _companyRepository.UpdateAsync(company, cancellationToken);
        return true;
    }
}
