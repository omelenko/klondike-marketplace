﻿using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class UpdateSellerCompanyCommandHandler : IRequestHandler<UpdateSellerCompanyCommand, bool>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public UpdateSellerCompanyCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(UpdateSellerCompanyCommand request, CancellationToken cancellationToken)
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

        // Оновлюємо компанію
        company.Update(
            name: request.Name,
            slug: request.Slug != null ? new Slug(request.Slug) : null,
            description: request.Description,
            image: request.ImageUrl != null ? new Url(request.ImageUrl) : null,
            contactEmail: request.ContactEmail != null ? new Email(request.ContactEmail) : null,
            contactPhone: request.ContactPhone != null ? new Phone(request.ContactPhone) : null,
            addressRegion: request.AddressRegion,
            addressStreet: request.AddressStreet,
            addressCity: request.AddressCity,
            addressPostalCode: request.AddressPostalCode,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            metaImage: request.MetaImage != null ? new Url(request.MetaImage) : null
        );

        await _companyRepository.UpdateAsync(company, cancellationToken);
        return true;
    }
}
