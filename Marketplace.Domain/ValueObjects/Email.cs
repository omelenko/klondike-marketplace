using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record Email
{
    public string Value { get; init; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Електронна адреса не може бути пустою.");
        if (!IsValidEmail(value))
            throw new DomainException("Неправильний формат елктронної адреси.");

        Value = value.ToLowerInvariant();
    }

    private static bool IsValidEmail(string email)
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

    // Override ToString to return just the email value
    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;

    public override string ToString() => Value;
}
