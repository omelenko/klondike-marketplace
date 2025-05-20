using System.Text.RegularExpressions;
using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record Slug
{
    public string Value { get; init; }

    public const byte MaxLength = 80;

    public Slug(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Слаг не може бути пустим.");
        if (!Regex.IsMatch(value, @"^[a-z0-9-]+$"))
            throw new DomainException("Слаг може містити тільки маленькі літери, цифри, та дефіси.");
        if (value.Length > MaxLength)
            throw new DomainException("Слаг не має перевищувати 80 символів.");

        Value = value;
    }

    public static implicit operator string(Slug slug) => slug.Value;

    public override string ToString() => Value;
}