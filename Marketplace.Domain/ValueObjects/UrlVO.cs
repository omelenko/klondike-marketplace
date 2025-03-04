using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record UrlVO
{
    public string Value { get; init; }

    public UrlVO(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("URL cannot be empty.");
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uriResult) ||
            (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            throw new DomainException("Must be a valid HTTP/HTTPS URL.");

        Value = value;
    }

    public static implicit operator string(UrlVO url) => url.Value;
}