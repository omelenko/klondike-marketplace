using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record AddressVO
{
    public string Region { get; init; }
    public string City { get; init; }
    public string Street { get; init; }
    public string PostalCode { get; init; }

    public const byte MaxLength = 100;
    public const byte MaxLengthStreet = 200;
    public const byte MaxLengthPostalCode = 20;

    public AddressVO(string region, string city, string street, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(region))
            throw new DomainException("Регіон не може бути пустим.");
        if (string.IsNullOrWhiteSpace(city))
            throw new DomainException("Місто не може бути пустим.");
        if (string.IsNullOrWhiteSpace(street))
            throw new DomainException("Вулиця не може бути пустою.");
        if (string.IsNullOrWhiteSpace(postalCode) || !IsValidPostalCode(postalCode))
            throw new DomainException("Неправильний поштовий індекс.");
        if (region.Length > MaxLength)
            throw new DomainException("Регіон перевищує максимальну кількість символів.");
        if (city.Length > MaxLength)
            throw new DomainException("Місто перевищує максимальну кількість символів.");
        if (street.Length > MaxLengthStreet)
            throw new DomainException("Вулиця перевищує максимальну кількість символів.");
        if (postalCode.Length > MaxLengthPostalCode)
            throw new DomainException("Поштовий індекс перевищує максимальну кількість символів.");

        Region = region;
        City = city;
        Street = street;
        PostalCode = postalCode;
    }

    private static bool IsValidPostalCode(string postalCode)
    {
        // Приклад валідації, можна адаптувати під конкретний формат
        return postalCode.Length >= 5 && postalCode.All(char.IsLetterOrDigit);
    }

    public override string ToString() => $"{Street}, {City}, {Region}, {PostalCode}";
}