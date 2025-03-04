using System.Text.RegularExpressions;
using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record SlugVO
{
    public string Value { get; init; }

    public const byte MAX_LENGTH = 80;

    public SlugVO(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Слаг не може бути пустим.");
        if (!Regex.IsMatch(value, @"^[a-z0-9-]+$"))
            throw new DomainException("Слаг може містити тільки маленькі літери, цифри, та дефіси.");
        if (value.Length > MAX_LENGTH)
            throw new DomainException("Слаг не має перевищувати 80 символів.");

        Value = value;
    }

    public static implicit operator string(SlugVO slug) => slug.Value;
}