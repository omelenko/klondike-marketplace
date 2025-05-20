﻿using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Company;

public class PatchSellerCompanyCommandHandler : IRequestHandler<PatchSellerCompanyCommand, bool>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;

    public PatchSellerCompanyCommandHandler(
        ICompanyRepository companyRepository,
        ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task<bool> Handle(PatchSellerCompanyCommand request, CancellationToken cancellationToken)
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

        // Оновлюємо компанію відповідно до патчу
        foreach (var field in request.PatchData)
        {
            switch (field.Key.ToLower())
            {
                case "name":
                    if (field.Value is string name)
                        company.Name = name;
                    break;
                case "slug":
                    if (field.Value is string slug)
                        company.Slug = new Slug(slug);
                    break;
                case "description":
                    if (field.Value is string description)
                        company.Description = description;
                    break;
                case "imageurl":
                case "image":
                    if (field.Value is string imageUrl)
                        company.Image = new Url(imageUrl);
                    break;
                case "contactemail":
                case "email":
                    if (field.Value is string email)
                        company.ContactEmail = new Email(email);
                    break;
                case "contactphone":
                case "phone":
                    if (field.Value is string phone)
                        company.ContactPhone = new Phone(phone);
                    break;
                case "addressregion":
                case "region":
                    if (field.Value is string region)
                        company.Address = company.Address with { Region = region };
                    break;
                case "addressstreet":
                case "street":
                    if (field.Value is string street)
                        company.Address = company.Address with { Street = street };
                    break;
                case "addresscity":
                case "city":
                    if (field.Value is string city)
                        company.Address = company.Address with { City = city };
                    break;
                case "addresspostalcode":
                case "postalcode":
                    if (field.Value is string postalCode)
                        company.Address = company.Address with { PostalCode = postalCode };
                    break;
                case "metatitle":
                    if (field.Value is string metaTitle)
                        company.Meta = company.Meta with { Title = metaTitle };
                    break;
                case "metadescription":
                    if (field.Value is string metaDescription)
                        company.Meta = company.Meta with { Description = metaDescription };
                    break;
                case "metaimage":
                    if (field.Value is string metaImage)
                        company.Meta = company.Meta with { Image = new Url(metaImage) };
                    break;
            }
        }

        await _companyRepository.UpdateAsync(company, cancellationToken);
        return true;
    }
}
