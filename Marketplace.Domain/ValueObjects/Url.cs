using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record Url
{
    public string Value { get; init; }

    public Url(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("URL cannot be empty.");
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uriResult) ||
            (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            throw new DomainException("Must be a valid HTTP/HTTPS URL.");

        Value = value;
    }

    public static implicit operator string(Url url) => url.Value;

    public override string ToString() => Value;
}