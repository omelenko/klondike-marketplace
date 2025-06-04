using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public class CompanyRequestData
{
    public string Name { get; private set; }
    public string Slug { get; private set; }
    public string Description { get; private set; }
    public string ImageUrl { get; private set; }
    public string ContactEmail { get; private set; }
    public string ContactPhone { get; private set; }
    public string AddressRegion { get; private set; }
    public string AddressCity { get; private set; }
    public string AddressStreet { get; private set; }
    public string AddressPostalCode { get; private set; }
    public string MetaTitle { get; private set; }
    public string MetaDescription { get; private set; }
    public string MetaImageUrl { get; private set; }

    private CompanyRequestData() { } // Для EF Core

    public CompanyRequestData(
        string name,
        string slug,
        string description,
        string imageUrl,
        string contactEmail,
        string contactPhone,
        string addressRegion,
        string addressCity,
        string addressStreet,
        string addressPostalCode,
        string metaTitle,
        string metaDescription,
        string metaImageUrl)
    {
        ValidateData(name, slug, description, contactEmail, contactPhone, 
                    addressRegion, addressCity, addressStreet, addressPostalCode,
                    metaTitle, metaDescription);

        Name = name;
        Slug = slug;
        Description = description;
        ImageUrl = imageUrl ?? string.Empty;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        AddressRegion = addressRegion;
        AddressCity = addressCity;
        AddressStreet = addressStreet;
        AddressPostalCode = addressPostalCode;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        MetaImageUrl = metaImageUrl ?? string.Empty;
    }

    private void ValidateData(
        string name,
        string slug,
        string description,
        string contactEmail,
        string contactPhone,
        string addressRegion,
        string addressCity,
        string addressStreet,
        string addressPostalCode,
        string metaTitle,
        string metaDescription)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Назва компанії не може бути пустою.");
        if (name.Length > 100)
            throw new DomainException("Назва компанії не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("Slug компанії не може бути пустим.");
        if (slug.Length > 100)
            throw new DomainException("Slug компанії не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Опис компанії не може бути пустим.");
        if (description.Length > 1000)
            throw new DomainException("Опис компанії не може перевищувати 1000 символів.");

        if (string.IsNullOrWhiteSpace(contactEmail))
            throw new DomainException("Контактний email не може бути пустим.");
        if (!IsValidEmail(contactEmail))
            throw new DomainException("Некоректний формат email.");

        if (string.IsNullOrWhiteSpace(contactPhone))
            throw new DomainException("Контактний телефон не може бути пустим.");

        if (string.IsNullOrWhiteSpace(addressRegion))
            throw new DomainException("Регіон не може бути пустим.");
        if (string.IsNullOrWhiteSpace(addressCity))
            throw new DomainException("Місто не може бути пустим.");
        if (string.IsNullOrWhiteSpace(addressStreet))
            throw new DomainException("Вулиця не може бути пустою.");
        if (string.IsNullOrWhiteSpace(addressPostalCode))
            throw new DomainException("Поштовий код не може бути пустим.");

        if (string.IsNullOrWhiteSpace(metaTitle))
            throw new DomainException("Meta title не може бути пустим.");
        if (metaTitle.Length > 100)
            throw new DomainException("Meta title не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(metaDescription))
            throw new DomainException("Meta description не може бути пустим.");
        if (metaDescription.Length > 200)
            throw new DomainException("Meta description не може перевищувати 200 символів.");
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is not CompanyRequestData other) return false;
        return Name == other.Name && Slug == other.Slug && ContactEmail == other.ContactEmail;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Slug, ContactEmail);
    }
}
