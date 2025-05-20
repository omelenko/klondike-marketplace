﻿using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Company;

public class GetSellerCompanySettingsQueryHandler : IRequestHandler<GetSellerCompanySettingsQuery, CompanySettingsResponse>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public GetSellerCompanySettingsQueryHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<CompanySettingsResponse> Handle(GetSellerCompanySettingsQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо зв'язок користувача з компанією
        var companyUsers = await _companyUserRepository.GetAllAsync(
            filter: cu => cu.UserId == request.UserId,
            cancellationToken: cancellationToken
        );
        
        var companyUser = companyUsers.FirstOrDefault();
        if (companyUser == null)
            return null;

        // Перевіряємо, чи користувач є власником компанії
        if (!companyUser.IsOwner)
            return null;

        // Отримуємо компанію
        var company = await _companyRepository.GetByIdAsync(companyUser.CompanyId, cancellationToken);
        if (company == null)
            return null;

        // Створюємо відповідь з налаштуваннями компанії
        return new CompanySettingsResponse
        {
            CompanyId = company.Id,
            ContactEmail = company.ContactEmail.Value,
            ContactPhone = company.ContactPhone.Value,
            AddressRegion = company.Address.Region,
            AddressStreet = company.Address.Street,
            AddressCity = company.Address.City,
            AddressPostalCode = company.Address.PostalCode,
            MetaTitle = company.Meta.Title,
            MetaDescription = company.Meta.Description,
            MetaImage = company.Meta.Image?.Value
        };
    }
}
