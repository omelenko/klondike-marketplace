using System.Text.RegularExpressions;
using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record PhoneVO
{
    public string Value { get; init; }

    public PhoneVO(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Телефон не може бути пустим.");
        if (!IsValidUkrainianPhone(value))
            throw new DomainException("Неправильний формат Українського телефонного номеру. Очікується: +380XXYYYYYYY");

        Value = value;
    }

    private static bool IsValidUkrainianPhone(string phone)
    {
        var regex = new Regex(@"^\+380\d{9}$"); // +380 followed by 9 digits
        return regex.IsMatch(phone);
    }

    public static implicit operator string(PhoneVO phone) => phone.Value;
}